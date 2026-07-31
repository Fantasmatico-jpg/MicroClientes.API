# MicroClientes.API

Microservicio desarrollado con ASP.NET Core y Entity Framework Core para la gestión de clientes.

## Tecnologías utilizadas

- ASP.NET Core
- Entity Framework Core
- SQL Server
- Docker
- Docker Compose
- Swagger

---

# Dockerización del Microservicio Clientes

## Construir la imagen

```bash
docker build -t microclientes-api:1.0 .
```

## Levantar los servicios

```bash
docker compose up -d --build
```

## Ver los contenedores

```bash
docker compose ps
```

## Ver los logs de la API

```bash
docker compose logs -f microclientes-api
```

## Ver los logs de SQL Server

```bash
docker compose logs -f service-sql
```

## Detener los servicios

```bash
docker compose down
```

## Reiniciar los servicios

```bash
docker compose restart
```

## Ver las imágenes Docker

```bash
docker images
```

## Ver los volúmenes

```bash
docker volume ls
```

## Ver las redes Docker

```bash
docker network ls
```

## Acceder a Swagger

Una vez levantados los contenedores, abrir en el navegador:

```
http://localhost:8081/swagger
```

## Autor

Desarrollado como práctica de la asignatura **Aplicaciones Distribuidas**.