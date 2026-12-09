#region usings

using System.Diagnostics;
using PartituraMagica.Lib.Domain;

#endregion

namespace PartituraMagica.Lib.PageEditing
{
	/**
	 * Remove the splitter line under the current mouse position.
	 * Must be on a BoxSplitter shape. Asks for confirmation before removing.
	 * If the right column had a label and the left column did not, the label
	 * moves to the left column. If both had labels, the right label is deleted;
	 * in that case the confirmation message makes this explicit.
	 */
	public class RemoveSplitterCommand : PartituraCommandBase, ICommand
	{
		private readonly IMainWindow _mainWindow;

		public RemoveSplitterCommand(ICommandParameters p, IMainWindow mainWindow)
			: base(p)
		{
			_mainWindow = mainWindow;
		}

		public bool CanExecute()
		{
			return P.Active.CurrentPage != null
				&& _mainWindow.CurrentMousePosition != null
				&& P.Active.CurrentPage.GetShapeTypeAt(_mainWindow.CurrentMousePosition.Value) == Shape.BoxSplitter;
		}

		public void Execute()
		{
			Debug.Assert(CanExecute());
			if (!_mainWindow.Confirm("Remove split line?"))
				return;
			P.Active.Partitura.RemoveSplitterOnSelectedBox(P.Active.CurrentPageIndex,
				_mainWindow.CurrentMousePosition.Value, P.Panel);
		}
	}
}
