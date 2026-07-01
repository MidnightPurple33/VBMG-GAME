namespace Vbmg.InSet.World
{
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract(Player.PlayerInteractor interactor);
        void Interact(Player.PlayerInteractor interactor);
    }
}
