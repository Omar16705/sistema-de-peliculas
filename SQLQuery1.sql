Create database CRUD20250553
go
use CRUD20250553
go

create table peliculas(
id_pelicula int identity(1,1) primary key,
nombre varchar(50)not null,
director varchar(50) not null,
fechaLanzamiento date
);
go

INSERT INTO peliculas (nombre,director,fechaLanzamiento) VALUES('The Shawshank Redemtion','Frank Darabont','1994-09-23'),
('The Godfather','Francis Ford Coppola','1972-03-24'),
('Pulp Fiction','Quentin Tarantino','1994-10-14'),
('The Dark Knight','Christopher Nolan','2008-07-18'),
('Fight Club','Frank David Fincher','1999-10-15')

select *from peliculas

create table Generos (
idGenero int identity (1,1) primary key,
nombreGenero varchar (30),
idPelicula int,
foreign key (idPelicula) references Peliculas (id_pelicula)

);


insert into Generos values ('Ficcion Detectivesca',1),('Drama',2),
('Comedia Negra',3),('Crimen',5)

select * from Generos

select peliculas.id_pelicula, peliculas.nombre from Peliculas
inner join Generos
on Generos.idPelicula = peliculas.id_pelicula
where peliculas.nombre like  '%a%'


-- Tabla de Roles
 CREATE TABLE Roles (
 	IdRoles INT PRIMARY KEY IDENTITY,
 	Nombre NVARCHAR(50) UNIQUE NOT NULL
 );
 GO

 
 
 
-- Tabla de Usuarios con relación a Roles
 CREATE TABLE Usuarios (
 	IdUsuario INT PRIMARY KEY IDENTITY,
 	Nombre NVARCHAR(100),
 	Email NVARCHAR(100) UNIQUE,
 	clave NVARCHAR(255),
 	RolId INT,
 	FOREIGN KEY (RolId) REFERENCES Roles(IdRoles)
 );
 GO



 -- Insertar roles en la tabla Roles
 INSERT INTO Roles (Nombre)
 VALUES ('Administrador'), ('Empleado');
 
select IdRoles,Nombre from Roles;
 select * from Usuarios;

 

 