# MANUAL DE USO
## PROCESO APLICACIÓN DE LA BÁSCULA

**VERSIÓN:** 3.0 DEV
**FECHA:** 2026-08-12

---

# CONTENIDO

1. Aplicación báscula .................................................................................. 2
2. Validación de número de orden ............................................................. 3
3. Configuración del SAP ............................................................................ 4
4. Configuración del Puerto serial .............................................................. 6
5. Subir peso automáticamente .................................................................. 7
6. Modificar contraseña .............................................................................. 8

---

## Aplicación báscula

### Descripción de la interfaz

**Indicadores**

Cuando se inicia la aplicación ésta permite verificar la correcta conexión de la báscula y del SAP mostrando ambos indicadores de color verde, de lo contrario si uno o ambos indicadores se encuentran de color rojo, se tendrá que verificar la configuración.

**Estados de la báscula**

Indica al usuario de manera visual en que estado se encuentra la báscula para recibir el dato con el peso de las cajas.

- **Estado 0-3:** Es el estado inicial, indica que hay un peso disponible en la báscula para subirlo al SAP e imprimir un tiquete.

- **Estado 1:** Indica que ya el peso subió al SAP, y que es necesario quitar la caja y colocar una nueva. Sin embargo permite actualizar el peso mientras no se haya impreso el tiquete.

- **Estado 2:** Indica que no hay ninguna caja en la báscula pero que se ha cumplido el ciclo, si se pone una nueva caja la aplicación regresa al estado 0 para continuar el proceso.

---

## Controles

**Botón SUBIR AL SAP**
Este botón permite subir el peso captado por la báscula al SAP.

**Visualización de peso**
Permite mostrar al usuario el peso actual y el peso anterior.
- PESO: 0.0Kg
- PESO ANTERIOR: 45.0Kg

**Menú de configuración**
Este es el menú de configuración, permite modificar los parámetros para realizar la conexión del sistema con la báscula y el SAP.
- Configuración
- Opciones
- Ayuda

**Usuario/Estación**
Permite visualizar el usuario con el que se está registrando los pesos.

**Contador de cajas**
Permite contabilizar las cajas que pesan en la báscula.

**Reiniciar contador**
En el menú Opciones > Reiniciar contador - Permite reiniciar el contador de cajas a 0.

**Indicador de peso automático**
Permite mostrar al usuario la carga del peso automático, e indica cuando el peso ya está estable para procesarlo.

---

## Validación de número de orden

### Descripción

El sistema incluye validación para los números de orden que se ingresan antes de guardar el peso de referencia.

### Requisitos del número de orden

El número de orden debe cumplir con los siguientes requisitos:

1. **Longitud:** El número de orden debe tener **8 o 9 dígitos**.
2. **Formato:** Debe ser un valor numérico (solo números).
3. **Valor:** Debe ser mayor que 0 (cero).

### Mensajes de validación

Si el número de orden no cumple con los requisitos, el sistema mostrará los siguientes mensajes:

- **Si está vacío:** "Por favor verificar el número de la orden"
- **Si no tiene 8 o 9 dígitos:** "La orden [número] debe tener 8 o 9 digitos."
- **Si no es numérico o es menor o igual a 0:** "Por favor verificar el número de la orden: [número]"

### Ejemplo de uso

1. Ingrese el número de orden en el campo correspondiente
2. El sistema validará automáticamente el formato
3. Si la validación es correcta, podrá guardar el peso de referencia
4. Si hay un error, corrija el número de orden según el mensaje mostrado

**NOTA IMPORTANTE:** Esta validación solo aplica para la funcionalidad de "Guardar peso de referencia" que utiliza números de orden.

---

## Configuración del SAP

Permite establecer la conexión del **SAP** con la aplicación, para realizar este procedimiento simplemente se ingresa al menú de configuración y seleccionamos la opción **configuración del SAP**. A continuación se nos abrirá la ventana de autenticación donde sólo ingresará el personal autorizado con el usuario y la contraseña previamente configurada.

### Pasos para configurar:

**Paso 1:** Ir a Configuración > Configuración del SAP

**Paso 2:** Ingresar credenciales de autenticación
- Administrador: [ingrese usuario]
- Contraseña: [ingrese contraseña]
- Presionar botón "Autenticar"

**Paso 3:** Configurar parámetros del SAP

Después de autenticarse correctamente, se abrirá la ventana de configuración del SAP y allí podrá modificar los parámetros correspondientes para la conexión con el servidor. Donde el usuario y la contraseña serán iguales al que se utiliza para ingresar al SAP.

Campos a configurar:
- **SERVIDOR ODBC:** [ejemplo: alumina_linux_p]
- **USUARIO:** [usuario SAP]
- **CONTRASEÑA:** [contraseña SAP]

Después de completar los campos:
1. Presionar el botón **GUARDAR**
2. Verificar si la conexión es correcta con el botón **PROBAR**

**Paso 4:** Verificar conexión

Si la configuración es correcta, aparecerá el mensaje:
- **"Información actualizada correctamente"** (al guardar)
- **"PRUEBA DE CONEXIÓN EXITOSA"** (al probar)

### NOTA IMPORTANTE:

Cabe destacar que **sólo se puede registrar un usuario por equipo** y el mismo no podrá ser utilizado en otro equipo a menos que lo eliminen del equipo actual y esto podría realizarse a través del botón **ELIMINAR**.

Si intenta guardar un usuario que ya está registrado en otro equipo, saldrá el siguiente mensaje:

**"El usuario está asignado al equipo: PCE-SOPORT, debe usar un usuario diferente o borrar la configuración del equipo: PCE-SOPORT."**

### Eliminar configuración:

Después de **ELIMINAR** la configuración actual, el usuario registrado anteriormente ya no estará vinculado al equipo que lo utilizaba y podrá ser utilizado en el registro de otra báscula.

El sistema mostrará: **"La configuración actual ha sido eliminada correctamente"**

---

## Configuración del Puerto serial

Permite establecer los parámetros necesarios para la correcta conexión de la báscula con el sistema. Para realizar este procedimiento simplemente se ingresa al menú de configuración y seleccionamos la opción **configuración del puerto Serial**. A continuación se nos abrirá la ventana de autenticación donde sólo ingresará el personal autorizado con el usuario y la contraseña para poder realizar la configuración.

### Pasos para configurar:

**Paso 1:** Ir a Configuración > Configuración del puerto Serial

**Paso 2:** Autenticarse con credenciales
- Administrador: [ingrese usuario]
- Contraseña: [ingrese contraseña]
- Presionar "Autenticar"

**Paso 3:** Configurar puerto serial

A continuación, presionaremos el botón **ESCANEAR** y automáticamente buscará todos los puertos COM disponibles, y seleccionaremos el puerto donde esté conectada la báscula ejemplo: **COM1**.

Los demás parámetros dependerán del tipo de báscula a utilizar. En este caso dejaremos los parámetros por defecto como se indican:

**CONFIGURACIÓN DEL PUERTO:**
- **Puerto:** COM2 (seleccionar el puerto correcto)
- **BAUD RATE:** 9600
- **DATABITS:** 8
- **PARIDAD:** None
- **STOPBITS:** One
- **HANDSHAKE:** None

Seguido de esto:
1. Presionar botón **GUARDAR**
2. Presionar botón **CONECTAR**
3. Si todo está correcto saldrá el mensaje: **"CONEXIÓN EXITOSA"**
4. Para finalizar presionar **DESCONECTAR** y cerrar la ventana

---

## Subir peso automáticamente

Esta opción del menú permite programar al sistema para subir automáticamente el peso al SAP sin tener que presionar la tecla Enter. Lo que consiste en sólo colocar la caja en la báscula unos pocos segundos y el sistema calculará su peso y lo subirá al sistema inmediatamente.

### Activar función automática:

Para activar esta función sólo debemos:
1. Ir al menú **Opciones**
2. Presionar el botón **Cargar peso automáticamente**

### Indicadores:

Después de activar esta opción, el indicador cambiará su estado de color **Rojo** a color **Verde**.

Una vez el indicador se active el sistema estará listo para trabajar y podremos identificarlo también con el siguiente control gráfico el cual sirve para identificar cuando el peso de la báscula es estable para subir al SAP.

El control gráfico muestra 5 barras de colores:
- Rojo → Naranja → Amarillo → Verde claro → Verde
- Cuando las 5 barras están llenas, el peso es estable

### Desactivar función automática:

Para deshabilitar esta función sólo debemos:
1. Ir al menú **Opciones**
2. Presionar el botón **Subir peso manual**
3. El indicador cambiará su estado de color **Verde** a **Rojo** nuevamente

---

## Modificar contraseña

Este módulo permite realizar el cambio de contraseña, ya que el sistema viene con un usuario y contraseña por defecto los cuales son:

- **Usuario:** bascula
- **Contraseña:** bascula

### Pasos para cambiar contraseña:

**Paso 1:** Acceder al menú
- Ir a Configuración > Modificar contraseña

**Paso 2:** Completar formulario

A continuación se nos abrirá la ventana donde nos solicitará:
- **Administrador:** bascula (por defecto)
- **Contraseña anterior:** [ingrese contraseña actual]
- **Nueva contraseña:** [ingrese nueva contraseña]

**Paso 3:** Actualizar
- Presionar el botón **Actualizar**
- El sistema confirmará el cambio de contraseña

**IMPORTANTE:** Guarde la nueva contraseña en un lugar seguro. Esta contraseña será requerida para acceder a todas las configuraciones del sistema.

---

## Notas finales

- Este manual corresponde a la **versión 3.0 DEV** de la aplicación de báscula
- Para soporte técnico, contacte al administrador del sistema
- Mantenga actualizada la configuración del SAP y del puerto serial
- Realice pruebas periódicas de conectividad

---

**Documento generado:** 2026-08-12
**Versión de la aplicación:** 3.0 DEV
**Empresa:** Alumina
