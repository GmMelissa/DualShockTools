namespace DualShockTools.Core;

/// <summary>Implemented by forms that want to receive parsed controller input reports.</summary>
public interface IControllerInputConsumer
{
    void HandleControllerInput(InputChangeSet result);
}
