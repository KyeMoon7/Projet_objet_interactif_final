using UnityEngine;
using System.IO.Ports;
using System;

public class ArduinoJoystick : MonoBehaviour
{
    [Header("Serial Settings")]
    public string portName = "COM3"; // Match your Arduino IDE port
    public int baudRate = 115200;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float deadzone = 0.15f; // Prevents drift when joystick is centered

    private SerialPort serialPort;

    void Start()
    {
        serialPort = new SerialPort(portName, baudRate);
        serialPort.ReadTimeout = 10; // Prevents Unity from freezing if a packet is missed
        
        try
        {
            serialPort.Open();
        }
        catch (Exception e)
        {
            Debug.LogError("Could not open serial port: " + e.Message);
        }
    }

    void Update()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            try
            {
                // Read the line sent by Arduino
                string data = serialPort.ReadLine();
                string[] values = data.Split(',');

                if (values.Length == 3)
                {
                    // Convert 0-1023 range to -1.0 to 1.0
                    float rawX = float.Parse(values[0]);
                    float rawY = float.Parse(values[1]);
                    int button = int.Parse(values[2]);

                    float normX = (rawX - 512f) / 512f;
                    float normY = (rawY - 512f) / 512f;

                    // Apply deadzone to stop jitter
                    if (Mathf.Abs(normX) < deadzone) normX = 0f;
                    if (Mathf.Abs(normY) < deadzone) normY = 0f;

                    // Move the GameObject (X and Z axes for 3D ground movement)
                    Vector3 movement = new Vector3(normX, 0f, normY);
                    transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);

                    // Jump or trigger action on button press
                    if (button == 1)
                    {
                        Debug.Log("Joystick Button Pressed!");
                    }
                }
            }
            catch (TimeoutException)
            {
                // Ignore timeout exceptions when waiting for the next Arduino frame
            }
        }
    }

    void OnApplicationQuit()
    {
        // Always close the port when exiting Play mode
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
        }
    }
}
