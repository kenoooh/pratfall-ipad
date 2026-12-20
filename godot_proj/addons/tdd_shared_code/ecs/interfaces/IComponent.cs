public interface IComponent
{
	IEntity Entity { get; }

	T GetEntity<T>() where T : class;

	ComponentType GetComponentType();

	void RegisterComponent();
}
