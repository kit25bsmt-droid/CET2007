# CET2007
# IoT Device Monitor

## Project Overview
IoT Device Monitor is a C# console application developed to manage and monitor IoT devices. It allows users to register devices, view their information, search for devices, update their status and sort them.

## Features
- Add new IoT devices.
- View all registered devices.
- Search devices by ID.
- Update device status.
- Sort devices by ID.
- Save and load device information using JSON.
- Record application activities in a text log file.
- Support Temperature Sensor and Motion Sensor types.

## Technologies Used
- C#
- .NET 10
- Visual Studio
- JSON
- GitHub
- Unit Testing

## How to Run
1. Clone or download this repository.
2. Open the solution file in Visual Studio.
3. Build the solution.
4. Run the IoTDeviceMonitor project.
5. Use the console menu to select the required operation.

## Design and Coding
The project uses object-oriented programming, interfaces and the Singleton design pattern.
The application separates its functionality into Models, Services and Utilities folders to improve code organisation and maintainability.

## Testing
The project includes a separate `IoTDeviceMonitor.Tests` project. The final test run completed with seven passed tests and zero failed tests.
