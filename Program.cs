// See https://aka.ms/new-console-template for more information
using tpmodul3_103082400023;

kodePos kp = new kodePos();

Console.WriteLine("Masukkan Nama Kelurahan");
string kelurahan = Console.ReadLine();

string hasil = kp.getKodePos(kelurahan);
Console.WriteLine( kelurahan + hasil);

DoorMachine pintu = new DoorMachine(); 
pintu.bukaPintu();
pintu.kunciPintu();