# Prerequisite

1. Install docker. https://docs.docker.com/get-docker/
2. Install RabbitMQ
3. Install Seq for logging
4. Install PostgreSQL

# RabbitMQ

1. Pull docker
docker pull rabbitmq

2. Run docker
docker run -d --restart unless-stopped --hostname my-rabbit --name meddata-rabbit -p 8080:15672 -p 5672:5672 -e RABBITMQ_DEFAULT_USER=rabbit -e RABBITMQ_DEFAULT_PASS=rabbit rabbitmq:3-management

RabbitMQ management UI URL - http://localhost:8080


# Logging

1. Pull docker
docker pull datalust/seq

2. Run docker
docker run --name seq -d --restart unless-stopped -e ACCEPT_EULA=Y -p 5341:80 datalust/seq:latest

Seq UI URL - http://localhost:5341


# Migrations

## Add-Migrations with dotnet
dotnet ef migrations add {some_migration_name} -c {DbContext} -o Infrastructure\Migrations

## Add-Migrations to Common Service (Sample)
dotnet ef migrations add initial -c CommonDbContext -o Infrastructure\Migrations

## Select project in Package-Manager Console
## AddMigration with PM
Add-Migration {some_migration_name} -o Infrastructure\Migrations 
## Or
Add-Migration {some_migration_name} -context {CommonDbContext} -o Infrastructure\Migrations 

