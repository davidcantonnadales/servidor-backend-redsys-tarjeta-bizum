using RedsysBizumDemo.Web.Configuration;
using RedsysBizumDemo.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services
    .AddOptions<RedsysOptions>()
    .Bind(builder.Configuration.GetSection(RedsysOptions.SectionName))
    .ValidateDataAnnotations()
    .Validate(options => options.Terminal.Length <= 3, "Terminal must be 3 digits.")
    .ValidateOnStart();
builder.Services.AddSingleton<IRedsysService, RedsysService>();
builder.Services.AddSingleton<IPaymentStore, InMemoryPaymentStore>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
