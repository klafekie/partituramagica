#region usings

using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PartituraMagica.Lib.Domain;

#endregion

namespace PartituraMagica.Lib.PartituraCommands
{
	public class OpenCommand : PartituraCommandBase, ICommand
	{
		private readonly ICommandFactory _commandFactory;
		private readonly IMainWindow _mainWindow;
		private readonly IRuntimeRepository _runtimeRepository;
		private readonly ITextureCache _textureCache;
		public string Path { get; set; }

		public OpenCommand(ICommandParameters p, IMainWindow mainWindow, ICommandFactory commandFactory,
			ITextureCache textureCache, IRuntimeRepository runtimeRepository)
			: base(p)
		{
			_mainWindow = mainWindow;
			_commandFactory = commandFactory;
			_textureCache = textureCache;
			_runtimeRepository = runtimeRepository;
		}

		public void Execute()
		{
			string chosenFile = Path ?? P.FileSystem.ShowOpenPartituraDialog();
			if (chosenFile != null)
			{
				_commandFactory.Create<ClosePartituraCommand>().TryExecute();
				if (!P.Active.IsOpen)
				{
					string aString = P.FileSystem.ReadFile(chosenFile);
					PartituraJsonMemento mem = JsonSerializer.Deserialize<PartituraJsonMemento>(aString);
					Partitura partitura = new Partitura(mem);
					P.Active.Open(chosenFile, partitura);

					var allImages = new List<string>();
					int pageCount = P.Active.GetPageCount();
					for (int i = 0; i < pageCount; i++) allImages.Add(P.Active.GetImagePath(i));
					foreach (string image in allImages) _textureCache.AddImage(image);

					_commandFactory.Create<ShowFirstPageCommand>().TryExecute();
					_mainWindow.PartPattern = P.Active.Partitura.PartPattern;
					_mainWindow.ShowPartituraInfo(P.Active);

					PlayerMemento runtime = _runtimeRepository.Load(P.Active.RuntimePath);
					_mainWindow.EditorZoom = runtime.EditorZoom;
				}
			}
		}

		public bool CanExecute()
		{
			return Path == null || File.Exists(Path);
		}
	}
}