namespace Lythuyetlopvadoituong2;
//public: cho phep truy cap tu ben ngoai
//private: chi dc truy cap trong class Player
//Protected: giong private nhung cho con ke thua truy cap 
// Kế thừa !!!
// 1. kế thừa là gì ? tại sao cần nó ?
// 2. Biết cách tạo lớp cha, lớp con 
// 3. Hàm khởi tạo trong kế thừa 
// 4. Hiểu rõ từ protected 
// 5. Áp dụng kế thừa để giảm trùng lặp mã nguồn
public class Player
{
    private string name;
    private string health;
    private string speed;
    //Constructor

    public Player(string name, string health, string speed)
    {
        this.name = name;
        this.health = health;
        this.speed = speed;
    }
}