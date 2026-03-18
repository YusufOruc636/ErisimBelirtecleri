namespace CoreLib;

public class DeviceBase
{
    protected int battareylabel = 100;

    private void Realibrate()
    {
        Console.WriteLine("batarya kaşibre edildi");
    }
    public int GetBattery=> battareylabel;

    protected void Drain(int amount)
    {
        battareylabel=Math.Max(0, battareylabel-amount);
        Realibrate();
    }

}
