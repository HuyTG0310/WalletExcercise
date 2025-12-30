var builder = WebApplication.CreateBuilder(args);
//build -> injection thư viện
builder.Services.AddRazorPages();   //DI thư viện razor web
builder.Services.AddServerSideBlazor(); //DI thư viện server side
builder.Services.AddHttpClient();       //DI service HTTP: dùng để gọi từ server blazor đến server khác để lấy dữ liệu
//client side -> thực hiện ở máy người dùng, server -> gửi về sererver xử lý xong gửi lại client (do đó clinet k biết)


var app = builder.Build();
app.UseHttpsRedirection();      //https
app.MapGet("/landing", () => Results.File("Landing.html"));
app.MapBlazorHub();     //map endpoint cho SignalR, giúp sv gửi diff UI, client nhận & update DOM
app.MapFallbackToPage("/_Host");    //file chọn chạy đầu tiên
app.UseStaticFiles();   //middle ware để sử dụng các file tĩnh như css, js, img
//vd: localhost:xxxx/products/black-car.jpg



app.Run();  //web được start khi dotnet run
