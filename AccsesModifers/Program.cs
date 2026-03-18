using CoreLib;

Console.WriteLine("---Erisim Belirtecleri---");

var accses = new AccessShowcase();

Console.WriteLine($"Public:{accses.PublicInfo}");
Console.WriteLine($"private:{accses.ReadPraviteInfo()}");
// internal ile procted e ulasamayız 


var phone = new DerivedPhone();
Console.WriteLine($"sarj seviyesi:{phone.GetBattery}");
phone.Use();
Console.WriteLine($"kullanım sonrası seviyesi:{phone.GetBattery}");

var facede= new InternalUtilityFacede();
Console.WriteLine($"facede:{facede.UseInternalUtility()}");

Console.ReadKey();