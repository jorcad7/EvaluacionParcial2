# Sistema de Gestión Hospitalaria

Aplicación web ASP.NET Core MVC con C#, Entity Framework Core y MySQL para administrar pacientes, doctores y citas médicas.

## Requisitos

- .NET SDK 10
- MySQL (por ejemplo, el incluido en XAMPP)

## Configuración

1. Inicie MySQL y cree la base de datos `hospital_db`.
2. Cree las tablas con el siguiente esquema:

   ```sql
   CREATE DATABASE IF NOT EXISTS hospital_db;
   USE hospital_db;

   CREATE TABLE pacientes (
       paciente_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
       nombre VARCHAR(100) NOT NULL,
       apellido VARCHAR(100) NOT NULL,
       fecha_nacimiento DATE NOT NULL,
       telefono VARCHAR(20) NOT NULL
   );

   CREATE TABLE doctores (
       doctor_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
       nombre VARCHAR(100) NOT NULL,
       apellido VARCHAR(100) NOT NULL,
       especialidad VARCHAR(100) NOT NULL,
       telefono VARCHAR(20) NOT NULL
   );

   CREATE TABLE citas (
       cita_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
       paciente_id INT NOT NULL,
       doctor_id INT NOT NULL,
       fecha_cita DATETIME NOT NULL,
       motivo VARCHAR(255) NULL,
       estado ENUM('Programada', 'Completada', 'Cancelada') DEFAULT 'Programada',
       INDEX (paciente_id),
       INDEX (doctor_id),
       CONSTRAINT citas_ibfk_1 FOREIGN KEY (paciente_id) REFERENCES pacientes (paciente_id) ON DELETE CASCADE,
       CONSTRAINT citas_ibfk_2 FOREIGN KEY (doctor_id) REFERENCES doctores (doctor_id) ON DELETE CASCADE
   );
   ```
3. Configure `ConnectionStrings:conexion` en `appsettings.json` con su usuario y contraseña local de MySQL.
4. Desde la carpeta del proyecto, ejecute:

   ```powershell
   dotnet run
   ```

Abra en el navegador la dirección local que muestra el comando.

## Funcionalidad

- CRUD de pacientes y doctores con validación de nombres, teléfono y campos requeridos.
- Programación y edición de citas con selección de paciente y doctor existentes.
- Validación de claves relacionadas y prevención de citas simultáneas para el mismo doctor.
- Protección contra eliminación de pacientes o doctores que tengan citas registradas.
- Validación en servidor y en los formularios del navegador.
- Interfaz responsive basada en Bootstrap para navegación, formularios y listados.
