using System; 
 class Printer
 { 
     public Printer()
     { 
         Console.WriteLine("Printer ready."); 
     } 
     public void Print(string document)
     { 
         Console.WriteLine($"Printing: {document}"); 
     } 
     ~Printer()
     { 
         Console.WriteLine("Printer shut down."); 
     } 
 } 
 class Program
 { 
     static void Main()
     { 
         Printer printer = new Printer(); 
         printer.Print("Invoice_2025.pdf"); 
         printer = null; 
         GC.Collect(); 
         GC.WaitForPendingFinalizers(); 
         Console.WriteLine("Print job done."); 
     } 
 }