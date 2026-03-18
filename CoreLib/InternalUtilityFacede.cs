namespace CoreLib;

public class InternalUtilityFacede
{
  public string UseInternalUtility()
    {
        var util = new InternalUtility();
        return util.Ping();
    }

}
