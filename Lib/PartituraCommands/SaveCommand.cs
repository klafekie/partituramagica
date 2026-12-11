#region usings

using System.Diagnostics;
using PartituraMagica.Lib.Domain;

#endregion

namespace PartituraMagica.Lib.PartituraCommands
{
	public class SaveCommand : PartituraCommandBase, ICommand
	{
		private readonly IMainWindow _mainWindow;
		private readonly IRuntimeRepository _runtimeRepository;

		public SaveCommand(ICommandParameters p, IMainWindow mainWindow, IRuntimeRepository runtimeRepository)
			: base(p)
		{
			_mainWindow = mainWindow;
			_runtimeRepository = runtimeRepository;
		}

		public void Execute()
		{
			Debug.Assert(CanExecute());
			string path = P.Active.Path;

			if (path != null) P.Active.Save(path);
			_mainWindow.ShowPartituraInfo(P.Active);

			if (path != null)
			{
				PlayerMemento memento = _runtimeRepository.Load(P.Active.RuntimePath);
				memento.EditorZoom = _mainWindow.EditorZoom;
				_runtimeRepository.Save(P.Active.RuntimePath, memento);
			}
		}

		public bool CanExecute()
		{
			return P.Active != null && P.Active.IsOpen
			                        && P.Active.Partitura.HasChanges;
		}
	}
}