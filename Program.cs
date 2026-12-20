using AutoMapper;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

var config = new MapperConfiguration(cfg => cfg.CreateMap<Source, Target>());
var target = config.CreateMapper().Map<Target>(new Source { Name = "echo" });

using var image = new Image<Rgba32>(1, 1);
Console.WriteLine($"{target.Name} {image.Width}x{image.Height}");

class Source { public string Name { get; set; } = ""; }
class Target { public string Name { get; set; } = ""; }
