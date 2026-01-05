using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Threading;
using UnityEngine;
using SerialLib; // namespace from DLL (SerialInputEngine, TimestampConverter)

// NOTE: this file lives inside Unity project's Assets/ (not in DLL).
// This version avoids any #define/#undef after tokens to prevent CS1032.

[Serializable]
public class SerialWrapperConfig
{
    public string portName = "COM6";
    public int baudRate = 115200;
    public int readTimeoutMs = 100;

    public double bufferTime = 0.12;
    public double maxExtrapolation = 0.06;
    public float deadzone = 0.05f;
    public float smoothingAlpha = 0.2f;

    public double timeoutSeconds = 0.5;
    public bool immediateZeroOnTimeout = true;

    public bool useVirtualInput = true;

    public bool autoReload = true;
    public float reloadCheckInterval = 1.0f;

    public string configFileName = "serial_config.json";
}

public class SerialToVirtualInputWrapper : MonoBehaviour
{
    [Header("Config file (leave empty to use default next to exe)")]
    [Tooltip("Absolute path or relative filename. If empty, will use serial_config.json next to the built executable.")]
    public string configFilePath = "";

    [Header("Runtime")]
    public string activeConfigPath = "";
    public bool configLoaded = false;

    [Header("Serial port (overridden by config)")]
    public string portName = "/tmp/ttyV1";
    public int baudRate = 115200;
    public int readTimeoutMs = 100;

    [Header("Engine / interpolation (overridden by config)")]
    public double bufferTime = 0.12;
    public double maxExtrapolation = 0.06;
    public float deadzone = 0.05f;
    public float smoothingAlpha = 0.2f;

    [Header("Timeout behavior (overridden by config)")]
    [Tooltip("If no serial data received within this many seconds, treat input as zero.")]
    public double timeoutSeconds = 0.5;
    [Tooltip("If true, clear buffer (immediate zero). If false, smoothing will lerp values toward zero.")]
    public bool immediateZeroOnTimeout = true;

    [Header("Runtime options (overridden by config)")]
    public bool useVirtualInput = true; // if false, fallback to Unity Input.GetAxis

    // internal config object
    SerialWrapperConfig config = new SerialWrapperConfig();

    SerialPort serial;
    Thread readThread;
    volatile bool running = false;
    ConcurrentQueue<string> incoming = new ConcurrentQueue<string>();

    SerialInputEngine engine;

    // wrapper-level last received time (host seconds)
    double wrapperLastReceivedHostSeconds = -1.0;

    // config reload tracking
    DateTime lastConfigWriteTime = DateTime.MinValue;
    float reloadTimer = 0f;

    void Awake()
    {
        // Resolve config path and load config
        activeConfigPath = ResolveConfigPath(configFilePath, config.configFileName);
        LoadOrCreateConfig(activeConfigPath);

        ApplyConfigToFields();

        // setup engine
        engine = new SerialInputEngine();
        ApplyConfigToEngine();

        // mark loaded
        configLoaded = true;
    }

    void Start()
    {
        TryOpenSerial();
        UpdateConfigWriteTime();
    }

    string ResolveConfigPath(string givenPath, string defaultFilename)
    {
        string filename = string.IsNullOrEmpty(givenPath) ? defaultFilename : givenPath;

        if (Path.IsPathRooted(filename))
            return filename;

        var candidates = new System.Collections.Generic.List<string>();

        try
        {
            string parentOfData = null;
            try { parentOfData = Path.GetDirectoryName(Application.dataPath); } catch { parentOfData = null; }
            if (!string.IsNullOrEmpty(parentOfData))
                candidates.Add(parentOfData);

            try
            {
                string grand = Path.GetDirectoryName(parentOfData);
                if (!string.IsNullOrEmpty(grand) && !candidates.Contains(grand))
                    candidates.Add(grand);
            }
            catch { }

            try
            {
                string pers = Application.persistentDataPath;
                if (!string.IsNullOrEmpty(pers) && !candidates.Contains(pers))
                    candidates.Add(pers);
            }
            catch { }

            try
            {
                if (!string.IsNullOrEmpty(Application.dataPath) && !candidates.Contains(Application.dataPath))
                    candidates.Add(Application.dataPath);
            }
            catch { }
        }
        catch { }

        foreach (var c in candidates)
        {
            string combined = Path.Combine(c, filename);
            if (File.Exists(combined))
                return combined;
        }

        string primary = candidates.Count > 0 ? candidates[0] : Application.persistentDataPath;
        if (string.IsNullOrEmpty(primary)) primary = Directory.GetCurrentDirectory();
        string chosen = Path.Combine(primary, filename);
        return chosen;
    }

    void LoadOrCreateConfig(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var loaded = JsonUtility.FromJson<SerialWrapperConfig>(json);
                if (loaded != null)
                    config = loaded;
                else
                    Debug.LogWarning($"SerialToVirtualInputWrapper: Failed to parse config JSON at {path}, using defaults.");
            }
            else
            {
                string json = JsonUtility.ToJson(config, true);
                try { Directory.CreateDirectory(Path.GetDirectoryName(path)); } catch { }
                File.WriteAllText(path, json);
                Debug.Log($"SerialToVirtualInputWrapper: Created default config at {path}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"SerialToVirtualInputWrapper: LoadOrCreateConfig error: {ex.Message}");
        }
    }

    void SaveConfig(string path)
    {
        try
        {
            string json = JsonUtility.ToJson(config, true);
            File.WriteAllText(path, json);
            UpdateConfigWriteTime();
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"SerialToVirtualInputWrapper: SaveConfig error: {ex.Message}");
        }
    }

    void UpdateConfigWriteTime()
    {
        try
        {
            if (File.Exists(activeConfigPath))
                lastConfigWriteTime = File.GetLastWriteTimeUtc(activeConfigPath);
        }
        catch { lastConfigWriteTime = DateTime.MinValue; }
    }

    void ApplyConfigToFields()
    {
        if (config == null) return;

        portName = config.portName;
        baudRate = config.baudRate;
        readTimeoutMs = config.readTimeoutMs;

        bufferTime = config.bufferTime;
        maxExtrapolation = config.maxExtrapolation;
        deadzone = config.deadzone;
        smoothingAlpha = config.smoothingAlpha;

        timeoutSeconds = config.timeoutSeconds;
        immediateZeroOnTimeout = config.immediateZeroOnTimeout;

        useVirtualInput = config.useVirtualInput;
    }

    void ApplyConfigToEngine()
    {
        if (engine == null) return;

        engine.BufferTimeSeconds = bufferTime;
        engine.MaxExtrapolationSeconds = maxExtrapolation;
        engine.Deadzone = deadzone;
        engine.SmoothingAlpha = smoothingAlpha;
        engine.TimeoutSeconds = timeoutSeconds;
        engine.ImmediateZeroOnTimeout = immediateZeroOnTimeout;
    }

    void TryOpenSerial()
    {
        CloseSerial();

        try
        {
            serial = new SerialPort(portName, baudRate);
            serial.NewLine = "\n";
            serial.ReadTimeout = readTimeoutMs;
            serial.Open();
            running = true;
            readThread = new Thread(ReadLoop) { IsBackground = true };
            readThread.Start();
            Debug.Log($"SerialToVirtualInputWrapper: Opened {portName} @ {baudRate}");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"SerialToVirtualInputWrapper: Failed to open {portName}: {e.Message}");
        }
    }

    void CloseSerial()
    {
        running = false;
        try { if (readThread != null && readThread.IsAlive) readThread.Join(200); } catch { }
        try { if (serial != null && serial.IsOpen) serial.Close(); } catch { }
        serial = null;
    }

    void ReadLoop()
    {
        while (running && serial != null && serial.IsOpen)
        {
            try
            {
                string line = serial.ReadLine();
                if (!string.IsNullOrEmpty(line)) incoming.Enqueue(line);
            }
            catch (TimeoutException) { }
            catch (Exception e)
            {
                Debug.LogWarning("Serial read loop exception: " + e.Message);
                break;
            }
        }
    }

    void Update()
    {
        if (config.autoReload)
        {
            reloadTimer += Time.deltaTime;
            if (reloadTimer >= config.reloadCheckInterval)
            {
                reloadTimer = 0f;
                CheckReloadConfig();
            }
        }

        string last = null;
        while (incoming.TryDequeue(out string s)) last = s;

        double nowHostSec = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;

        if (last != null)
        {
            TimestampConverter conv = new TimestampConverter((long tMs) => tMs / 1000.0);
            engine.ProcessLine(last, conv);
            wrapperLastReceivedHostSeconds = nowHostSec;
        }

        engine.Update(Time.deltaTime, nowHostSec);

        if (wrapperLastReceivedHostSeconds >= 0.0)
        {
            double age = nowHostSec - wrapperLastReceivedHostSeconds;
            if (age > timeoutSeconds)
            {
                if (immediateZeroOnTimeout)
                {
                    engine.ClearBuffer();
                }
            }
        }
    }

    void CheckReloadConfig()
    {
        try
        {
            if (!File.Exists(activeConfigPath)) return;
            DateTime w = File.GetLastWriteTimeUtc(activeConfigPath);
            if (w > lastConfigWriteTime)
            {
                Debug.Log("SerialToVirtualInputWrapper: Detected config change; reloading.");
                LoadOrCreateConfig(activeConfigPath);
                ApplyConfigToFields();
                ApplyConfigToEngine();
                CloseSerial();
                TryOpenSerial();
                lastConfigWriteTime = w;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("SerialToVirtualInputWrapper: CheckReloadConfig error: " + ex.Message);
        }
    }

    public float GetAxis(string name)
    {
        if (!useVirtualInput)
            return UnityEngine.Input.GetAxis(name);

        double nowHostSec = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
        return engine.GetAxis(name, nowHostSec);
    }

    public float GetSmoothedAxis(string name)
    {
        return engine.GetSmoothedAxis(name);
    }

    public void SaveCurrentConfig()
    {
        config.portName = portName;
        config.baudRate = baudRate;
        config.readTimeoutMs = readTimeoutMs;
        config.bufferTime = bufferTime;
        config.maxExtrapolation = maxExtrapolation;
        config.deadzone = deadzone;
        config.smoothingAlpha = smoothingAlpha;
        config.timeoutSeconds = timeoutSeconds;
        config.immediateZeroOnTimeout = immediateZeroOnTimeout;
        config.useVirtualInput = useVirtualInput;

        SaveConfig(activeConfigPath);
    }

    void OnApplicationQuit()
    {
        CloseSerial();
    }

    void OnDisable()
    {
        CloseSerial();
    }
}