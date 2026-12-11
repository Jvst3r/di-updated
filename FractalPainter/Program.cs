using FractalPainting.Application;
using FractalPainting.Application.Actions;
using FractalPainting.Infrastructure.UiActions;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton<IApiAction, KochFractalAction>();
services.AddSingleton<IApiAction, GetImageSettingsAction>();
services.AddSingleton<IApiAction, GetPaletteSettingsAction>();
services.AddSingleton<IApiAction, DragonFractalAction>();
services.AddSingleton<IApiAction, UpdateImageSettingsAction>();
services.AddSingleton<IApiAction, UpdatePaletteSettingsAction>();

var serviceProvider = services.BuildServiceProvider();
var app = serviceProvider.GetRequiredService<App>();

await app.Run();