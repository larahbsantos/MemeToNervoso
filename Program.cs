string fraseDigitada, fraseMemeToNervoso;
Console.WriteLine("Usuário, o que você pensa sobre mim?");
fraseDigitada = Console.ReadLine();

fraseMemeToNervoso = 
   $"{fraseDigitada.Remove(10)}...NÃO,PERA...\n Tô nervoso";
 Console.WriteLine(fraseMemeToNervoso);
    