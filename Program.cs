int width = 7;
int height = 5;
int area = width * height;
Console.WriteLine("El area es:" + area);
int perimetro = (2 * width) + (2 * height);
Console.WriteLine("El perimetro es:" + perimetro); 
width += 3;
height +=2;

area = width * height;
perimetro = (2 * width) + (2 * height);
Console.WriteLine("Los valores finales son:\nAltura:" + height);
Console.WriteLine("Ancho:" + width);
Console.WriteLine("Área:" + area);
Console.WriteLine("Perímetro:" + perimetro);
