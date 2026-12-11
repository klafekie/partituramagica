#region usings

using System.Text.Json;

#endregion

namespace PartituraMagica.Lib.Domain
{
	public class RuntimeRepository : IRuntimeRepository
	{
		private readonly IFileSystem _fileSystem;

		public RuntimeRepository(IFileSystem fileSystem)
		{
			_fileSystem = fileSystem;
		}

		public PlayerMemento Load(string runtimePath)
		{
			if (!_fileSystem.FileExists(runtimePath)) return new PlayerMemento();
			return JsonSerializer.Deserialize<PlayerMemento>(_fileSystem.ReadFile(runtimePath));
		}

		public void Save(string runtimePath, PlayerMemento memento)
		{
			_fileSystem.WriteFile(runtimePath, JsonSerializer.Serialize(memento));
		}
	}
}
