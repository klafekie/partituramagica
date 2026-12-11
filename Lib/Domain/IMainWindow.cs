#region usings


#endregion

namespace PartituraMagica.Lib.Domain
{
	/**
	 * This itfs contains functionality from the main window that
	 * is not part of the DrawingPanel
	 * <seealso cref="IDrawingPanel" />
	 */
	public interface IMainWindow
	{
		string PartPattern { get; set; }

		bool IsEnabled { get; set; }

		float EditorZoom { get; set; }

		Point? CurrentMousePosition { get; }
		Point? PreviousMousePosition { get; }
		Shape CurrentMouseShape { get; }

		void ShowPartituraInfo(IEditedPartitura active);
		void ClearPartituraInfo();

		void MessageBox(string text);
		bool Confirm(string message);
		void CloseAndExit();
		bool Activate();
	}
}