using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("🔌 Đang kết nối tới OrderHub...");

var hubConnection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5222/orderhub")
    .Build();

// Đăng ký lắng nghe sự kiện "ReceiveOrderStatus" từ Server
hubConnection.On<string, string>("ReceiveOrderStatus", (orderId, status) =>
{
    Console.WriteLine("\n─────────────────────────────────────");
    Console.WriteLine($"[NHẬN THÔNG BÁO] Đơn hàng {orderId} đã chuyển sang trạng thái: {status}");
    Console.WriteLine("─────────────────────────────────────\n");
});

await hubConnection.StartAsync();

Console.WriteLine("✅ Đã kết nối thành công với OrderHub.");
Console.WriteLine("⏳ Đang chờ thông báo từ server... (Nhấn phím bất kỳ để thoát)");

// Giữ chương trình chạy liên tục cho đến khi người dùng nhấn phím
Console.ReadLine();

await hubConnection.StopAsync();
Console.WriteLine("👋 Đã ngắt kết nối. Tạm biệt!");
