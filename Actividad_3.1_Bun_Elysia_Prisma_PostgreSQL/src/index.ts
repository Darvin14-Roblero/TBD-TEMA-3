import { Elysia, t } from "elysia";
import { PrismaClient } from "@prisma/client";

const prisma = new PrismaClient();
const port = 3000;

const personaSchema = t.Object({
  nombre: t.String({ minLength: 2, maxLength: 80 }),
  apellido: t.String({ minLength: 2, maxLength: 80 }),
  correo: t.String({ format: "email", maxLength: 120 }),
  telefono: t.Optional(t.String({ maxLength: 20 }))
});

const app = new Elysia()
  .get("/", () => ({
    mensaje: "API de Personas funcionando con Bun, Elysia, Prisma y PostgreSQL",
    recurso: "/api/personas"
  }))
  .get("/api/personas", async () => {
    const personas = await prisma.persona.findMany({ orderBy: { id: "desc" } });
    return { total: personas.length, datos: personas };
  })
  .get("/api/personas/:id", async ({ params, set }) => {
    const id = Number(params.id);
    if (!Number.isInteger(id) || id <= 0) {
      set.status = 400;
      return { mensaje: "El ID debe ser un número entero positivo." };
    }
    const persona = await prisma.persona.findUnique({ where: { id } });
    if (!persona) {
      set.status = 404;
      return { mensaje: "Persona no encontrada." };
    }
    return persona;
  })
  .post("/api/personas", async ({ body, set }) => {
    try {
      const persona = await prisma.persona.create({ data: body });
      set.status = 201;
      return { mensaje: "Persona registrada correctamente.", datos: persona };
    } catch (error) {
      if (isUniqueError(error)) {
        set.status = 409;
        return { mensaje: "Ya existe una persona registrada con ese correo." };
      }
      set.status = 500;
      return { mensaje: "No fue posible registrar la persona." };
    }
  }, { body: personaSchema })
  .put("/api/personas/:id", async ({ params, body, set }) => {
    const id = Number(params.id);
    if (!Number.isInteger(id) || id <= 0) {
      set.status = 400;
      return { mensaje: "El ID debe ser un número entero positivo." };
    }
    try {
      const existe = await prisma.persona.findUnique({ where: { id } });
      if (!existe) {
        set.status = 404;
        return { mensaje: "Persona no encontrada." };
      }
      const persona = await prisma.persona.update({ where: { id }, data: body });
      return { mensaje: "Persona actualizada correctamente.", datos: persona };
    } catch (error) {
      if (isUniqueError(error)) {
        set.status = 409;
        return { mensaje: "El correo ya está asociado a otra persona." };
      }
      set.status = 500;
      return { mensaje: "No fue posible actualizar la persona." };
    }
  }, { body: personaSchema })
  .delete("/api/personas/:id", async ({ params, set }) => {
    const id = Number(params.id);
    if (!Number.isInteger(id) || id <= 0) {
      set.status = 400;
      return { mensaje: "El ID debe ser un número entero positivo." };
    }
    const existe = await prisma.persona.findUnique({ where: { id } });
    if (!existe) {
      set.status = 404;
      return { mensaje: "Persona no encontrada." };
    }
    await prisma.persona.delete({ where: { id } });
    return { mensaje: "Persona eliminada correctamente." };
  })
  .onError(({ code, error, set }) => {
    console.error("Error de API:", error);
    if (code === "VALIDATION") {
      set.status = 400;
      return { mensaje: "Los datos enviados no cumplen con el formato requerido." };
    }
    set.status = 500;
    return { mensaje: "Ocurrió un error interno en la API." };
  })
  .listen(port);

function isUniqueError(error: unknown): boolean {
  return typeof error === "object" && error !== null &&
    "code" in error && (error as { code?: string }).code === "P2002";
}

console.log(`API disponible en http://localhost:${app.server?.port}`);
console.log("Ruta de personas: /api/personas");
console.log("Presiona Ctrl + C para detener el servidor.");
