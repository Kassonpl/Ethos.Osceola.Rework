using Ethos.OsceolaRework.API;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);
builder.AddApi();

var app = builder.Build();
app.Configure();
await app.RunAsync();
