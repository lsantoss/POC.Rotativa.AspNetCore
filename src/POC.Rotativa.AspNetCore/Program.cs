using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var mvcBuilder = builder.Services.AddControllersWithViews();

#if DEBUG
#pragma warning disable ASPDEPR003
mvcBuilder.AddRazorRuntimeCompilation();
#pragma warning restore ASPDEPR003
#endif

var app = builder.Build();
app.UseExceptionHandler("/Error/Error");
app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions { OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "no-cache" });
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Customer}/{action=Index}/{id?}");
RotativaConfiguration.Setup(app.Environment.ContentRootPath, OperatingSystem.IsWindows() ? "Tools" : "/usr/local/bin");
app.Run();
