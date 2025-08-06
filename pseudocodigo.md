INICIO
    // Puerta 1
    ESCRIBIR("Bienvenido a la Puerta del Tiempo")  
    ESCRIBIR("Para abrirla, debes ser mayor de 18 años.")  

    // Pedir datos al usuario  
    ESCRIBIR("Ingresa tu año de nacimiento: ")  
    LEER(nacimiento)  

    ESCRIBIR("Ingresa tu edad actual: ")  
    LEER(edad)  

    // Condición para abrir la Puerta 1  
    SI (edad > 18) Y (nacimiento MOD 2 == 0) ENTONCES  
        ESCRIBIR("La Puerta del Tiempo se abre!. Puedes pasar.")  
    SINO  
        ESCRIBIR("La puerta sigue cerrada... No cumples las condiciones.")  
    FIN_SI  

    // Puerta 2
    ESCRIBIR("Bienvenido a la Puerta de los Sabios")  
    ESCRIBIR("Responde correctamente:")  
    ESCRIBIR("¿Cuál es la capital de Francia? (Escribe tu respuesta)")  
    LEER(respuesta)  

    // Condición para abrir la Puerta 2 
    SI (respuesta EN MINÚSCULAS == "parís") ENTONCES  
        ESCRIBIR("Respuesta correcta!. La puerta se abre.")  
    SINO  
        ESCRIBIR("Incorrecto. La puerta permanece cerrada.")  
    FIN_SI  

    // Puerta 3: La Puerta del Equilibrio  
    ESCRIBIR("Bienvenido a la Puerta del Equilibrio")  
    ESCRIBIR("Debes ingresar un número entre 1 y 100.")  
    ESCRIBIR("Si el número es divisible entre 3 y 5, la puerta se abrirá.")  
    LEER(numero)  

    // Condición para abrir la Puerta 3  
    SI (numero >= 1 Y numero <= 100) Y (numero MOD 3 == 0 Y numero MOD 5 == 0) ENTONCES  
        ESCRIBIR("El número ", numero, " es mágico! La puerta se abre.")  
    SINO  
        ESCRIBIR("El número no cumple las condiciones. La puerta sigue cerrada.")  
    FIN_SI  
FIN
