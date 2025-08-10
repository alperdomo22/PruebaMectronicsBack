Este proyecto se realizó con .Net 8 y está documentada el API con Swagger.

Para ejecutar el proyecto correctamente primero se debe clonar este repositorio, posterior a esto se debe crear en SQL Server una base de datos con el nombre "PruebaMectronics".
Cuando ya se tenga creada la base de datos se debe ejecutar desde Visual Studio en la consola del Administrador de paquetes el comando "update-database -StartupProject PruebaMectronicsApi",
para que este comando se ejcute correctamente se debe seleccionar "Infraestructure" como proyecto predeterminado, esto creará todas las tablas con sus respectivas relaciones en la base de datos que se creó a mano anteriormente.

Una vez ejecutado este comando se correran las migraciones y se tendra lista la base de datos con los datos base para las pruebas en las tablas que se crearon.
