using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SignatureStudio.Blazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.RegisterCustomElement<SignaturePreview>(SignaturePreview.TagName);

await builder.Build().RunAsync();
