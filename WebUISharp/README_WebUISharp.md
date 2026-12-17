# NewTun.WebUISharp for C#

[build-status]: https://img.shields.io/github/actions/workflow/status/VinhTin-AQUA/newtun-libs/publish-nuget.yml?style=for-the-badge&logo=githubactions&logoColor=C0CAF5&labelColor=414868&label=Build
[last-commit]: https://img.shields.io/github/last-commit/VinhTin-AQUA/newtun-libs?style=for-the-badge&logo=github&logoColor=C0CAF5&labelColor=414868
[license]: https://img.shields.io/github/license/VinhTin-AQUA/newtun-libs?style=for-the-badge&logo=opensourcehardware&label=License&logoColor=C0CAF5&labelColor=414868&color=8c73cc
[dotnet]: https://img.shields.io/badge/.NET-8.0%2B-8c73cc?style=for-the-badge&logo=dotnet&logoColor=C0CAF5&labelColor=414868
[nuget]: https://img.shields.io/nuget/v/NewTun.WebUISharp?style=for-the-badge&logo=nuget&logoColor=C0CAF5&labelColor=414868&color=7664C6

[![build-status]][build-status] [![last-commit]][last-commit] [![license]][license] [![dotnet]][dotnet] [![nuget]][nuget]

> WebUI for C# is a comprehensive wrapper library for the WebUI framework, allowing you to build desktop applications using any web browser as the GUI. This library provides a complete .NET binding to the native WebUI library, enabling C# developers to create cross-platform desktop applications with web technologies (HTML, CSS, JavaScript).

## Table of Contents

- [Features](#features)
- [Installation](#installation)
- [Examples](#examples)
- [License](#license)
- [Acknowledgments](#acknowledgments)

## Features

- 🚀 **Cross-platform**: Works on Windows, Linux, and macOS
- 📦 **Lightweight**: Minimal overhead, uses native web browser
- 🔄 **Two-way Communication**: Seamless C# ↔ JavaScript interaction
- 🎨 **Modern UI**: Use any frontend framework (React, Vue, Angular, Vanilla JS)
- 🛡️ **Type-safe**: Full C# type safety with complete API coverage
- ⚡ **High Performance**: Native performance with C# convenience
- 🔌 **Zero Dependencies**: No additional runtime requirements
- 🌐 **Multiple Browsers**: Supports Chrome, Edge, Firefox, Safari, and more
- 🔒 **Secure**: Uses private browser profiles

## Installation

### Prerequisites

- .NET 8.0 or higher

### Via NuGet

```bash
dotnet add package NewTun.WebUISharp
```

## Examples

### Run UI

- wwwroot

```txt
wwroot/
    │
    ├── styles.css
    └── index.html
```

- .csproj

```xml
<ItemGroup>
    <None Include="wwwroot\**\*">
        <CopyToOutputDirectory>Always</CopyToOutputDirectory>
        <CopyToPublishDirectory>Always</CopyToPublishDirectory>
    </None>
</ItemGroup>
```

- Program.cs

```cs
using WebUISharp;

namespace QuickTools.Windows
{
    internal class Program
    {
        private static void Main()
        {
            // create window
            var window = WebUI.NewWindow();
            
            WebUIBinder.BindAsyncFunctionWithNullValue(window, "upscaleImage", UpscaleImageHandler.UpscaleImage);
            WebUIBinder.BindAsyncFunctionWithNullValue(window, "libcaesiumCompressImage", LibcaesiumHandler.CompressImage);
            
            WebUIBinder.Bind(window, "openFolder", FolderHandler.OpenFolder);
            
            // Configuring for async
            WebUI.SetConfig(WebuiConfig.asynchronous_response, true);
            WebUI.SetEventBlocking(window, false);
            
            // Set root folder
            string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            WebUI.SetRootFolder(window, rootPath);
            WebUI.SetMinimumSize(window, 1000, 600);
            WebUI.SetSize(window, 1000, 600);
            WebUI.SetCenter(window);
            Console.WriteLine($"Root folder set to: {rootPath}");
            
            // Show window
            // WebUIManager.Show(window, "/wwwroot/index.html");
            WebUI.Show(window, "index.html");

            // Wait
            WebUI.Wait();
        }
    }
}

```

- Handler

```cs
using WebUISharp;

public class Notification<T>
{
    public string Action { get; set; } = "";
    public bool IsSuccess { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";   
    public T Data { get; set; } = default!;
}

public class WebUIResponse<T>
{
	public string Title { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string Action { get; set; } = string.Empty;
	public bool Success { get; set; }
	public T? Data { get; set; }
}

public static class GoogleSheetPasswordManagerHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };
    
    public static async Task<object?> GetAll(UIntPtr window, UIntPtr event_type, IntPtr element,
        UIntPtr event_number, UIntPtr bind_id)
    {
        var data = new Student();
        
        // returen data to client
        return SendResponse(window, event_number, CreateResponse("GetAll", data));
    }

    public static async Task<object?> Create(UIntPtr window, UIntPtr event_type, IntPtr element,
        UIntPtr event_number, UIntPtr bind_id)
    {
        // get request object from client
        var request = ReadRequest<Student>(window, event_number);
        if (request == null)
        {
            return SendResponse(window, event_number, CreateErrorResponse<Student>("Create", "Invalid request or API URL is not configured."));
        }

        var result = await StudentService.CreateAsync(request);

        // send data to client
        return SendResponse(window, event_number, CreateResponse("Create", result));
    }

    public static async Task<object?> Update(UIntPtr window, UIntPtr event_type, IntPtr element,
        UIntPtr event_number, UIntPtr bind_id)
    {
        // get request object from client
        var request = ReadRequest<Student>(window, event_number);

        var result = await StudentService.UpdateAsync(request);

        return SendResponse(window, event_number, CreateResponse("Update", result));
    }

    public static async Task<object?> Delete(UIntPtr window, UIntPtr event_type, IntPtr element,
        UIntPtr event_number, UIntPtr bind_id)
    {
        // get request object from client
        var request = ReadRequest<Student>(window, event_number);

        var result = await StudentService.RemoveAsync(request);

        return SendResponse(window, event_number, CreateResponse("Delete", result));
    }

    private static T? ReadRequest<T>(UIntPtr window, UIntPtr eventNumber) where T : class
    {
        var dataPtr = WebUI.InterfaceGetStringAt(window, eventNumber, UIntPtr.Zero);
        var jsonData = WebUI.PtrToString(dataPtr);

        return string.IsNullOrWhiteSpace(jsonData)
            ? null
            : JsonSerializer.Deserialize<T>(jsonData, JsonOptions);
    }

    private static WebUIResponse<T> CreateResponse<T>(string action, T? data, bool success = true,
        string description = "")
    {
        return new WebUIResponse<T>
        {
            Action = action,
            Title = action,
            Description = description,
            Success = success,
            Data = data
        };
    }

    private static WebUIResponse<T> CreateErrorResponse<T>(string action, string description)
    {
        return CreateResponse<T>(action, default, false, description);
    }

    private static WebUIResponse<T> SendResponse<T>(UIntPtr window, UIntPtr eventNumber,
        WebUIResponse<T> response)
    {
        WebUI.InterfaceSetResponse(window, eventNumber, JsonSerializer.Serialize(response, JsonOptions));
        return response;
    }
}
    
```

- Advance

```cs
using WebUISharp;

public class WebUIResponse<T>
{
	public string Title { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string Action { get; set; } = string.Empty;
	public bool Success { get; set; }
	public T? Data { get; set; }
}

public static class ApplicationHandlers
{
	public static async Task<WebUIResponse<List<ApplicationInfo>>> SearchApps(
		UIntPtr window,
		UIntPtr event_type,
		IntPtr element,
		UIntPtr event_number,
		UIntPtr bind_id)
	{
		const string action = "SearchApps";

		// get request object from client
		var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
			window,
			event_number,
			AppJsonContext.Default.ApplicationRequestDto);

		if (request == null)
		{
			return WebUIHandler.CreateErrorResponse<List<ApplicationInfo>>(action,
				"Invalid request or API URL is not configured.");
		}

		var apps = await ApplicationScanner.GetInstalledApplications(request.AppName);
		return WebUIHandler.CreateResponse(action, apps);
	}

	public static async Task<WebUIResponse<string>> FindExecutable(
		UIntPtr window,
		UIntPtr event_type,
		IntPtr element,
		UIntPtr event_number,
		UIntPtr bind_id)
	{
		const string action = "FindExecutable";

		var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
			window,
			event_number,
			AppJsonContext.Default.ApplicationRequestDto);

		if (request == null || string.IsNullOrWhiteSpace(request.AppName))
		{
			return WebUIHandler.CreateErrorResponse<string>(action, "AppName is required.");
		}

		var path = await ApplicationScanner.FindExecutable(request.AppName);
		return WebUIHandler.CreateResponse(action, path);
	}

	public static Task<WebUIResponse<List<string>>> FindUserFiles(
		UIntPtr window,
		UIntPtr event_type,
		IntPtr element,
		UIntPtr event_number,
		UIntPtr bind_id)
	{
		const string action = "FindUserFiles";

		var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
			window,
			event_number,
			AppJsonContext.Default.ApplicationRequestDto);

		if (request == null || string.IsNullOrWhiteSpace(request.AppName))
		{
			return Task.FromResult(
				WebUIHandler.CreateErrorResponse<List<string>>(action, "AppName is required."));
		}

		var files = ApplicationScanner.FindUserFiles(request.AppName);
		return Task.FromResult(WebUIHandler.CreateResponse(action, files));
	}

	public static async Task<WebUIResponse<List<string>>> FindServices(
		UIntPtr window,
		UIntPtr event_type,
		IntPtr element,
		UIntPtr event_number,
		UIntPtr bind_id)
	{
		const string action = "FindServices";

		var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
			window,
			event_number,
			AppJsonContext.Default.ApplicationRequestDto);

		if (request == null || string.IsNullOrWhiteSpace(request.AppName))
		{
			return WebUIHandler.CreateErrorResponse<List<string>>(action, "AppName is required.");
		}

		var services = await ApplicationScanner.FindServices(request.AppName);
		return WebUIHandler.CreateResponse(action, services);
	}
}

public static class WebUIHandler
{
	public static T? ReadRequest<T>(
		UIntPtr window,
		UIntPtr eventNumber,
		JsonTypeInfo<T> typeInfo)
		where T : class
	{
		var dataPtr = WebUI.InterfaceGetStringAt(
			window,
			eventNumber,
			UIntPtr.Zero);

		var jsonData = WebUI.PtrToString(dataPtr);

		return JsonHelper.Deserialize(jsonData, typeInfo);
	}

	public static WebUIResponse<T> CreateResponse<T>(
		string action,
		T? data,
		bool success = true,
		string description = "")
	{
		return new WebUIResponse<T>
		{
			Action = action,
			Title = action,
			Description = description,
			Success = success,
			Data = data
		};
	}

	public static WebUIResponse<T> CreateErrorResponse<T>(
		string action,
		string description)
	{
		return CreateResponse<T>(
			action,
			default,
			false,
			description);
	}
}

public static class WebUIBinding
{
	/// <summary>
	///     Bind một hàm async và gửi DUY NHẤT một response về client.
	///     Không dùng WebUIBinder.BindAsyncFunction/BindAsyncFunctionWithNullValue vì sau khi
	///     handler trả về, wrapper serialize kết quả thêm một lần bằng reflection-based
	///     System.Text.Json (đã bị tắt do PublishAot=true) rồi ghi "Error: ..." vào event,
	///     đè lên response thật. Ngoài ra wrapper còn truyền bind_id thay vì event_number.
	/// </summary>
	public static void BindAsyncFunction<TResponse>(
		UIntPtr window,
		string functionName,
		Func<UIntPtr, UIntPtr, IntPtr, UIntPtr, UIntPtr, Task<WebUIResponse<TResponse>>> handler,
		JsonTypeInfo<WebUIResponse<TResponse>> typeInfo)
	{
		WebUIBinder.Bind(window, functionName,
			(w, eventType, element, eventNumber, bindId) =>
			{
				_ = Task.Run(async () =>
				{
					WebUIResponse<TResponse> response;
					try
					{
						response = await handler(w, eventType, element, eventNumber, bindId);
					}
					catch (Exception ex)
					{
						Console.Error.WriteLine($"[{functionName}] {ex}");

						response = new WebUIResponse<TResponse>
						{
							Action = functionName,
							Title = functionName,
							Success = false,
							Description = ex.Message
						};
					}

					WebUI.InterfaceSetResponse(
						w,
						eventNumber,
						JsonHelper.Serialize(response, typeInfo));
				});
			});
	}
}

public static class HandlerRegistry
{
	/// <summary>
	///     Đăng ký toàn bộ function cho phía JavaScript.
	///     Tên function ở đây chính là tên dùng trong webui.call()/WebuiService.callJson().
	/// </summary>
	public static void RegisterAll(UIntPtr window)
	{
		WebUIBinding.BindAsyncFunction(window, "SearchApps",
			ApplicationHandlers.SearchApps,
			AppJsonContext.Default.WebUIResponseListApplicationInfo);

		WebUIBinding.BindAsyncFunction(window, "FindExecutable",
			ApplicationHandlers.FindExecutable,
			AppJsonContext.Default.WebUIResponseString);

		WebUIBinding.BindAsyncFunction(window, "FindUserFiles",
			ApplicationHandlers.FindUserFiles,
			AppJsonContext.Default.WebUIResponseListString);

		WebUIBinding.BindAsyncFunction(window, "FindServices",
			ApplicationHandlers.FindServices,
			AppJsonContext.Default.WebUIResponseListString);

		WebUIBinding.BindAsyncFunction(window, "Detect",
			PackageManagerHandlers.Detect,
			AppJsonContext.Default.WebUIResponseListString);

		WebUIBinding.BindAsyncFunction(window, "GetInstalledPackages",
			PackageManagerHandlers.GetInstalledPackages,
			AppJsonContext.Default.WebUIResponseListString);

		WebUIBinding.BindAsyncFunction(window, "FindRemainingFiles",
			SystemCleanerHandlers.FindRemainingFiles,
			AppJsonContext.Default.WebUIResponseListString);

		WebUIBinding.BindAsyncFunction(window, "FindAllFiles",
			SystemCleanerHandlers.FindAllFiles,
			AppJsonContext.Default.WebUIResponseListString);

		WebUIBinding.BindAsyncFunction(window, "GetOperatingSystem",
			SystemInfoHandlers.GetOperatingSystem,
			AppJsonContext.Default.WebUIResponseLinuxInfo);

		WebUIBinding.BindAsyncFunction(window, "RequestRootPermission",
			SystemInfoHandlers.RequestRootPermission,
			AppJsonContext.Default.WebUIResponseBoolean);
	}
}

// create window
var window = WebUI.NewWindow();
HandlerRegistry.RegisterAll(window);
```

### Callng c# function from UI

- You must be import webui.js in index.html

```html
<!doctype html>
<html lang="en">
	<head>
		<meta charset="UTF-8" />
		<meta name="viewport" content="width=device-width, initial-scale=1.0" />
		<title>Document</title>

		<!-- import webui.js -->
		<script src="webui.js"></script>

		...
	</head>

	<body>
		<div class="container">
			<h1>WebUI Async Examples</h1>

			<div>
				<h3>1. Non-blocking Long Task</h3>
				<button class="btn-primary" onclick="runLongTask()">Run 5s Task</button>
				<span id="status1"></span>
			</div>

			<div>
				<h3>2. Fetch Data</h3>
				<button class="btn-success" onclick="fetchData()">Fetch Data</button>
				<div id="dataResult"></div>
			</div>

			<div>
				<h3>3. Send Data</h3>
				<button class="btn-warning" onclick="sendData()">Send Data</button>
				<div id="sendResult"></div>
			</div>

			<div>
				<h3>4. Request-Response</h3>
				<button class="btn-danger" onclick="requestResponse()">Request Response</button>
				<div id="responseResult"></div>
			</div>

			<div id="result">Ready...</div>

			<button onclick="runAsync()">Run Async</button>
			<div id="result"></div>
		</div>

		<script>
			// 1. Non-blocking Long Task
			async function runLongTask() {
				document.getElementById('status1').textContent = ' Running...';
				document.getElementById('status1').className = 'loading';
				const result = await webui.call('longTask', 42);
				document.getElementById('status1').textContent = ' Done: ' + result;
				document.getElementById('status1').className = '';
			}

			// 2. Fetch Data
			async function fetchData() {
				document.getElementById('dataResult').textContent = 'Loading...';
				const data = await webui.call('getData');
				document.getElementById('dataResult').textContent = JSON.stringify(data, null, 2);
			}

			// 3. Send Data
			async function sendData() {
				const data = {
					name: 'Test User',
					email: 'test@example.com',
					message: 'Hello from browser!',
				};
				document.getElementById('sendResult').textContent = 'Sending...';
				const result = await webui.call('sendData', JSON.stringify(data));
				document.getElementById('sendResult').textContent = result;
			}

			// 4. Request-Response
			async function requestResponse() {
				const requestId = Date.now().toString();
				document.getElementById('responseResult').textContent = 'Requesting...';
				const result = await webui.call('requestData', requestId);
				document.getElementById('responseResult').textContent = result;
			}

			async function runAsync() {
				const result = await webui.call('asyncFunction');
				document.getElementById('result').textContent = JSON.stringify(result);
			}
		</script>
	</body>
</html>
```

```cs
using WebUISharp;

internal class Program
{
    private static void Main()
    {
        WebUIBinder.Bind(window, "longTask", ExampleHandlers.LongTaskHandler);
        WebUIBinder.Bind(window, "getData", ExampleHandlers.GetDataHandler);
        WebUIBinder.Bind(window, "sendData", ExampleHandlers.SendDataHandler);
        WebUIBinder.Bind(window, "requestData", ExampleHandlers.RequestDataHandler);
        WebUIBinder.BindAsyncFunction(window, "asyncFunction", ExampleHandlers.MyAsyncFunction);
    }
}

public static class ExampleHandlers
{
    // Handle time-consuming tasks without blocking the UI, such as complex calculations and large-scale data processing.
    public static void LongTaskHandler(UIntPtr window, UIntPtr event_type, IntPtr element, UIntPtr event_number, UIntPtr bind_id)
    {
        // Get parameter
        long param = WebUIBinder.webui_interface_get_int_at(window, event_number, UIntPtr.Zero);
        Console.WriteLine($"[LongTask] Started with param: {param}");

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(5000);
                long result = param * 2;

                // Return the result
                InterfaceMethods.webui_interface_set_response(window, event_number, result.ToString());
                Console.WriteLine($"[LongTask] Completed: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LongTask] Error: {ex.Message}");
                InterfaceMethods.webui_interface_set_response(window, event_number, $"Error: {ex.Message}");
            }
        });
    }

    // Fetch data from the backend
    public static void GetDataHandler(UIntPtr window, UIntPtr event_type, IntPtr element, UIntPtr event_number, UIntPtr bind_id)
    {
        Console.WriteLine("[GetData] Fetching data...");

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(1500);
                var data = new
                {
                    id = 123,
                    name = "Sample Data",
                    items = new[] { "Item1", "Item2", "Item3" },
                    timestamp = DateTime.Now
                };
                string json = JsonSerializer.Serialize(data);
                InterfaceMethods.webui_interface_set_response(window, event_number, json);
                Console.WriteLine("[GetData] Data returned");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetData] Error: {ex.Message}");
                InterfaceMethods.webui_interface_set_response(window, event_number, $"Error: {ex.Message}");
            }
        });
    }

    // Send data to the backend
    public static void SendDataHandler(UIntPtr window, UIntPtr event_type, IntPtr element, UIntPtr event_number, UIntPtr bind_id)
    {
        // Extract string data from the event.
        IntPtr dataPtr = InterfaceMethods.webui_interface_get_string_at(window, event_number, UIntPtr.Zero);
        string jsonData = MarshalHelper.PtrToString(dataPtr);
        Console.WriteLine($"[SendData] Received: {jsonData}");

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(2000);

                // Parse and validate data
                if (!string.IsNullOrEmpty(jsonData))
                {
                    using var doc = JsonDocument.Parse(jsonData);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("name", out var nameElement) &&
                        root.TryGetProperty("email", out var emailElement))
                    {
                        string name = nameElement.GetString() ?? "";
                        string email = emailElement.GetString() ?? "";
                        Console.WriteLine($"[SendData] Parsed: Name={name}, Email={email}");
                    }
                }

                InterfaceMethods.webui_interface_set_response(window, event_number, "Data saved successfully!");
                Console.WriteLine("[SendData] Data saved");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SendData] Error: {ex.Message}");
                InterfaceMethods.webui_interface_set_response(window, event_number, $"Error: {ex.Message}");
            }
        });
    }

    // Handling requests with unique IDs; typically used for asynchronous operations that require status tracking.
    public static void RequestDataHandler(UIntPtr window, UIntPtr event_type, IntPtr element, UIntPtr event_number, UIntPtr bind_id)
    {
        IntPtr requestIdPtr = InterfaceMethods.webui_interface_get_string_at(window, event_number, UIntPtr.Zero);
        string requestId = MarshalHelper.PtrToString(requestIdPtr);
        Console.WriteLine($"[RequestData] Request ID: {requestId}");

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(3000);
                var response = new
                {
                    requestId = requestId,
                    status = "success",
                    data = "Response data from backend",
                    timestamp = DateTime.Now
                };
                string json = JsonSerializer.Serialize(response);
                InterfaceMethods.webui_interface_set_response(window, event_number, json);
                Console.WriteLine($"[RequestData] Response sent for: {requestId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RequestData] Error: {ex.Message}");
                var errorResponse = new
                {
                    requestId = requestId,
                    status = "error",
                    error = ex.Message
                };
                string json = JsonSerializer.Serialize(errorResponse);
                InterfaceMethods.webui_interface_set_response(window, event_number, json);
            }
        });
    }

    // Async Function
    public static async Task<object> MyAsyncFunction(UIntPtr window, UIntPtr event_type, IntPtr element, UIntPtr event_number, UIntPtr bind_id)
    {
        // async with Task.Delay
        Console.WriteLine("[MyAsyncFunction] Step 1: Fetching data...");
        await Task.Delay(1000);

        Console.WriteLine("[MyAsyncFunction] Step 2: Processing data...");
        await Task.Delay(1000);

        Console.WriteLine("[MyAsyncFunction] Step 3: Saving to database...");
        await Task.Delay(1000);

        return new
        {
            id = 123,
            name = "Sample Data",
            status = "completed",
            processedAt = DateTime.Now,
            items = new[] { "Item1", "Item2", "Item3" }
        };
    }

    // ==================== Async Function return object object ====================
    public static async Task<object> UploadFileAsync(UIntPtr window, UIntPtr event_type, IntPtr element, UIntPtr event_number, UIntPtr bind_id)
    {
        // Retrieve data from JavaScript
        IntPtr dataPtr = InterfaceMethods.webui_interface_get_string_at(window, event_number, UIntPtr.Zero);
        string jsonData = MarshalHelper.PtrToString(dataPtr);

        Console.WriteLine($"[UploadFile] Received data length: {jsonData?.Length ?? 0}");

        // Parse JSON
        using var doc = JsonDocument.Parse(jsonData ?? "");
        var root = doc.RootElement;

        string fileName = root.GetProperty("fileName").GetString() ?? "";
        string fileContent = root.GetProperty("fileContent").GetString() ?? "";

        Console.WriteLine($"[UploadFile] File name: {fileName}");

        string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        if (!Directory.Exists(uploadDir))
        {
            Directory.CreateDirectory(uploadDir);
        }

        // Decode Base64 to array
        byte[] fileBytes = Convert.FromBase64String(fileContent);

        // save file
        string safeFileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Path.GetFileName(fileName)}";
        string filePath = Path.Combine(uploadDir, safeFileName);

        await File.WriteAllBytesAsync(filePath, fileBytes);

        Console.WriteLine($"[UploadFile] File saved: {filePath} ({fileBytes.Length} bytes)");

        // Return the result
        return new
        {
            status = "success",
            fileName = safeFileName,
            filePath = filePath,
            size = fileBytes.Length,
            message = "File uploaded successfully!"
        };
    }
}
```

### Setup with Angular

- Set up C# similarly to the above.
- You must be setup root folder for multi files in wwwroot

```cs
// Set root folder (directory containing the HTML file and assets)
string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
FileAndFolderMethods.webui_set_root_folder(window, rootPath);
Console.WriteLine($"Root folder set to: {rootPath}");

// Show window
WebUIManager.Show(window, "index.html");
```

- Angular

```ts
declare var webui: any;
```

- index.html

```html
<head>
	<script src="./webui.js"></script>
</head>
```

- Service

```ts
import { Injectable } from '@angular/core';

@Injectable({
	providedIn: 'root',
})
export class WebuiService {
	constructor() {}

	/**
	 * @param functionName Bound function name in C#
	 * @param args Input parameters
	 * @returns Promise with C# results
	 */
	call<T = any>(functionName: string, ...args: any[]): Promise<T> {
		return new Promise((resolve, reject) => {
			try {
				// Call webui.call with the function name and parameters
				// If there are multiple parameters, pass them as an array
				const result = webui.call(functionName, ...args);
				resolve(result);
			} catch (error) {
				reject(error);
			}
		});
	}

	/**
	 * Call the function with JSON parameters.
	 */
	callJson<T = any>(functionName: string, data: any): Promise<T> {
		return this.call<T>(functionName, JSON.stringify(data));
	}

	/**
	 * Upload files to the backend using chunking.
	 */
	async uploadFileChunked(file: File, chunkSize: number = 1024 * 1024): Promise<any> {
		const totalChunks = Math.ceil(file.size / chunkSize);

		// 1. Start session
		const startResult = await this.callJson('startUpload', {
			fileName: file.name,
			totalChunks: totalChunks,
		});
		const sessionId = startResult.sessionId;

		// 2. Upload chunk
		for (let i = 0; i < totalChunks; i++) {
			const start = i * chunkSize;
			const end = Math.min(start + chunkSize, file.size);
			const chunk = file.slice(start, end);

			const chunkBase64 = await this.readChunkAsBase64(chunk);

			await this.callJson('uploadChunk', {
				sessionId: sessionId,
				chunkIndex: i,
				chunkData: chunkBase64,
				totalChunks: totalChunks,
			});
		}

		// 3. Finish upload
		const finishResult = await this.callJson('finishUpload', {
			sessionId: sessionId,
		});

		return finishResult;
	}

	/**
	 * Read chunk as Base64
	 */
	private readChunkAsBase64(chunk: Blob): Promise<string> {
		return new Promise((resolve, reject) => {
			const reader = new FileReader();
			reader.onload = (e: any) => {
				const base64 = e.target.result.split(',')[1];
				resolve(base64);
			};
			reader.onerror = reject;
			reader.readAsDataURL(chunk);
		});
	}
}
```

- In component

```ts
import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ButtonModule } from '@openng/optimus-ui/button';
import { WebuiService } from './webui-service';

@Component({
	selector: 'app-root',
	imports: [RouterOutlet, ButtonModule],
	templateUrl: './app.html',
	styleUrl: './app.css',
})
export class App {
	protected readonly title = signal('quicktools-fe');

	constructor(private webuiService: WebuiService) {}

	async longTask() {
		const r = await this.webuiService.call<string>('longTask', 2);
		console.log(r);
	}

	async getData() {
		const r = await this.webuiService.call<any>('getData');
		console.log(r);
	}

	async sendData() {
		const r = await this.webuiService.callJson<string>('sendData', {
			name: 'Pootin',
			age: 10,
		});
		console.log(r);
	}

	async asyncFunction() {
		const r = await this.webuiService.call<string>('asyncFunction');
		console.log(r);
	}
}
```

## License

- This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- [WebUI](https://github.com/webui-dev/webui) - The underlying native library

> ⭐ Star this repository if you find it useful!
