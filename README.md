# CalculadoraDelegados

**Explicación del problema**

El problema consiste en desarrollar un sistema que permita ejecutar distintas operaciones matemáticas de forma dinámica, sin depender de múltiples condiciones utilizando delegados.

**Definición de delegados**

Un delegado es un tipo que representa referencias a métodos con una lista de parámetros determinada y un tipo de valor devuelto.

**¿Por qué usar delegados en vez de llamar métodos directamente?**

Es mejor utilizar delegados en lugar de llamar directamente a los métodos, ya que permiten que el programa sea más flexible, escalable y además estos facilitan agregar nuevas funciones sin modificar la lógica principal.

**Implementación de los delegados en mi proyecto (pasos)**

1. Creé el delegado público llamado “Operaciones” con dos parámetros, “a” y “b”, de tipo entero (int).
2. Definí los métodos sumar, restar, multiplicar y dividir.
3. Creé un Dictionary que relaciona una opción con cada método.
4. Posteriormente, cuando el programa está en ejecución, se le solicita al usuario la operación que desea realizar y que ingrese dos valores.
5. Por último, la operación se ejecuta de manera dinámica y retorna el resultado.

**Ejemplo de uso**

*-Entrada*

<img width="726" height="176" alt="image" src="https://github.com/user-attachments/assets/f5c3eefc-cc3d-4f57-8d47-ae7d9caf9385" />

*-Salida*

<img width="1694" height="180" alt="image" src="https://github.com/user-attachments/assets/d54c7378-71b1-4798-9b25-ec795c83f6c5" />

**Escenarios distintos**

*-Resta*

<img width="1710" height="462" alt="image" src="https://github.com/user-attachments/assets/9dd54dc8-fa73-498d-93b9-91169d55a66e" />

*-Multiplicación*

<img width="1710" height="505" alt="image" src="https://github.com/user-attachments/assets/ef8e630a-4c7b-4f3a-9c7e-7a947a04c7de" />

*-División*

<img width="1713" height="432" alt="image" src="https://github.com/user-attachments/assets/4db951af-e019-4a0f-a9f0-4fbdf37c6493" />







