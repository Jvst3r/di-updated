using Autofac;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Configurations;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Processing;
using TagCloudContainer.Services;
using TagCloudContainer.Sources;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Models.Interfaces;

namespace TagCloudContainer
{
    public static class ContainerConfig
    {
        public static string resourcesPath = Path.Combine(AppContext.BaseDirectory, "Resources");
        public static IContainer BuildContainer(string stopWordsPath)
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<WordCloudDataPreparer>();

            builder.RegisterType<WordCloudGenerator>();

            builder.RegisterType<ConsoleClient>();

            builder.RegisterType<TrimWordProcessor>()
                .As<IWordProcessor>();

            builder.RegisterType<LowerCaseWordProcessor>()
                .As<IWordProcessor>();

            var stopWords = File.ReadAllLines(stopWordsPath);

            builder
                .RegisterInstance(
                new StopWordProcessor(stopWords))
                .As<IWordProcessor>();


            builder.RegisterType<FileWordsSource>()
                .As<IFileWordsSource>();

            builder.RegisterType<WordPreProcessor>()
                .As<IWordPreProcessor>();

            builder.RegisterType<WordCounter>()
                .As<IWordCounter>();

            builder.RegisterType<SettingsReader>();

            builder.RegisterType<WordSizeCalculator>()
                .As<IWordSizeCalculator>();

            builder.RegisterType<SingleColorProvider>()
                .As<IWordColorProvider>();

            builder.RegisterType<PngImageSaver>()
                .As<IImageSaver>();

            builder.RegisterType<WordCloudDataPreparer>();
            builder.RegisterType<ConsoleClient>();
            builder.RegisterInstance<Func<Point, ICircularCloudLayouter>>(
                center => new CircularCloudLayouter(center));

            return builder.Build();
        }
    }
}
