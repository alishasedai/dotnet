var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Home World!");

app.MapGet("/about",() => {
   return "hello this is about page";
    });
    
// app.MapGet("/gallery",() => {
//    return "hello this is gallery page";
//     });

app.MapGet("/contact", () =>
{
    return "hello this is contact page";
});

app.Run();
