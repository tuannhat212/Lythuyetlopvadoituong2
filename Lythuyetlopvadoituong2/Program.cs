//Class - trong C#
//Kế thừa trong C#

using Lythuyetlopvadoituong2;

/*NamDoc a = new NamDoc("NamDoc");
a.Run(); // Su dung phuong thuc lop cha neu chinh no khong co phuong thuc Run 
a.Jump(); // Su dung phuong thuc cua chinh no
//C# khong ho tro da ke thua*/

// Bài 1. Person và Student
// - Tạo lớp Person gồm Name, Age.
// - Tạo lớp Student kế thừa Person, bổ sung StudentId.
// - Tạo 2 đối tượng Student và hiển thị thông tin.
Student hocSinh1 = new Student("HocSinh1",15, 224353);
Student hocSinh2 = new Student("HocSinh2",16, 222364);
hocSinh1.Display();
hocSinh2.Display();
// Bài 2. Animal và Dog
// - Tạo lớp Animal có Name và phương thức Eat().
// - Tạo lớp Dog kế thừa Animal, thêm Bark().
// - Kiểm tra Dog gọi được cả Eat() và Bark().
Dog conCho =  new Dog("Dau");
conCho.Eat();
conCho.Bark();
// Bài 3. Vehicle và Car
// - Tạo Vehicle gồm Brand, Year.
// - Tạo Car kế thừa Vehicle, thêm NumberOfDoors.
// - Viết Display().
Car xeMoi = new Car(4,"Toyota",2004);
xeMoi.Display();
// Bài 4. Constructor và base()
// - Tạo Employee gồm Name, Salary và constructor có tham số.
// - Tạo Manager kế thừa Employee, thêm Department.
// - Sử dụng base() gọi constructor lớp cha.
Manager person1 = new Manager("IT","Tuan",1000);
// Bài 5. protected
// - Tạo Person có protected Address.
// - Student kế thừa Person và hiển thị Address.
// - Thử truy cập Address từ Main() và giải thích vì sao lỗi.
Student2 hocSinh = new Student2("131432");
hocSinh.Display();
//string a = hocSinh.address; khong the truy cap tu main vi la proctected
//chi truy cap duoc o trong class con hoc cha thoi

// Bài 6. School Management
// - Thiết kế Person -> Student, Teacher.
// - Sử dụng constructor, base() và Display().
Student3 hs3 = new Student3("Huy",21,234363,3.4);
Teacher3 tg =  new Teacher3("Tai",35,"PPL",2000);
hs3.Display();
tg.Display();
// Bài 7. Hệ thống động vật
// - Animal -> Dog, Cat, Bird.
// - Dog có Bark(), Cat có Meow(), Bird có Fly().
// - Tạo đối tượng và gọi các phương thức.
Dog dog = new Dog("Dog");
dog.Bark();
Cat cat = new Cat("Cat");
cat.Meow();
Bird bird = new Bird("Bird");
bird.Fly();
// Bài 8. Thử thách
// - Thiết kế Person -> Employee -> Manager.
// - Manager có Bonus.
// - Viết Display() và tính Tổng thu nhập = Salary + Bonus.
Manager8 quanLy = new Manager8("QuanLy1",2000,2000, 234365,1000);
quanLy.Display();