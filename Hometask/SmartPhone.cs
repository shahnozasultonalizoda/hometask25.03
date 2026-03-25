namespace Hometask;

public class SmartPhone : Computer
{
    public int NumberOfSelfies { get; set; }

    public SmartPhone(int ram, int storage, string keyboard, int number)
        : base(ram, storage, keyboard)
    {
        NumberOfSelfies = number;
    }

    public void TakeSelfie()
    {
        NumberOfSelfies++;
    }
}