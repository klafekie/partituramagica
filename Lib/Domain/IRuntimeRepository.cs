namespace PartituraMagica.Lib.Domain
{
	public interface IRuntimeRepository
	{
		PlayerMemento Load(string runtimePath);
		void Save(string runtimePath, PlayerMemento memento);
	}
}
