# Actividad 3.1 — Bun, Elysia, Prisma y PostgreSQL

API REST académica para administrar personas mediante operaciones CRUD.

## Requisitos
- Bun instalado.
- PostgreSQL instalado y en ejecución.
- Visual Studio Code (recomendado).
- DBeaver (opcional, para administrar PostgreSQL).

## 1. Crear la base de datos
En DBeaver, conéctate a PostgreSQL y ejecuta:

```sql
CREATE DATABASE actividad31_db;
```

Prisma creará la tabla automáticamente al ejecutar la migración.

## 2. Configurar la conexión
Copia `.env.example`, renombra la copia como `.env` y coloca tu contraseña real:

```env
DATABASE_URL="postgresql://postgres:TU_PASSWORD@localhost:5432/actividad31_db?schema=public"
PORT=3000
```

Cambia también `postgres` si tu usuario de PostgreSQL es diferente.

## 3. Instalar dependencias
Abre la terminal en esta carpeta y ejecuta:

```powershell
bun install
```

## 4. Generar Prisma y crear las tablas

```powershell
bun run prisma:generate
bun run prisma:migrate --name inicial
```

## 5. Iniciar la API

```powershell
bun run dev
```

Abre `http://localhost:3000` para comprobar que responde.

## Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/` | Verifica que la API funciona |
| GET | `/api/personas` | Lista las personas |
| GET | `/api/personas/:id` | Consulta por ID |
| POST | `/api/personas` | Registra una persona |
| PUT | `/api/personas/:id` | Actualiza una persona |
| DELETE | `/api/personas/:id` | Elimina una persona |

### JSON de ejemplo para POST y PUT

```json
{
  "nombre": "Cynthia",
  "apellido": "Morales",
  "correo": "cynthia@example.com",
  "telefono": "9991234567"
}
```

Usa Bruno, Postman o Thunder Client con `Content-Type: application/json`.

## GitHub

El `.gitignore` excluye `.env` y `node_modules`. Para preparar el repositorio:

```powershell
git init
git add .
git commit -m "Actividad 3.1 API Bun Elysia Prisma PostgreSQL"
git branch -M main
```

Crea un repositorio vacío en GitHub y después ejecuta los comandos que GitHub te indique para agregar el remoto y subirlo. Nunca subas `.env`, porque contiene la contraseña de PostgreSQL.

## Estructura

```text
Actividad_3.1_Bun_Elysia_Prisma_PostgreSQL/
├── prisma/schema.prisma
├── src/index.ts
├── .env.example
├── .gitignore
├── package.json
├── tsconfig.json
└── README.md
```

No se incluye PostgreSQL, la contraseña ni `node_modules`: se configuran o instalan en tu computadora siguiendo los pasos anteriores.
