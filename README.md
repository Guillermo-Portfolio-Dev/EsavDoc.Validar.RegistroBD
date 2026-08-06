# EsavDoc.Validar.RegistroBD

Servicio/Consola en **.NET** orientado al procesamiento asíncrono de eventos y persistencia de datos. Escucha mensajes provenientes de **Azure Storage Queues** y realiza el registro validado directamente en una base de datos **SQL Server**.

---

## ⚡ Flujo de Trabajo

1. **Recepción:** Lee y desencola mensajes de manera asíncrona (`async/await`) desde Azure Storage Queue.
2. **Procesamiento:** Valida la estructura y consistencia de los datos recibidos.
3. **Persistencia:** Almacena los registros procesados en la base de datos SQL Server.

---

## 🛠️ Tecnologías Utilizadas

* **Lenguaje & Plataforma:** .NET / C#
* **Mensajería & Cloud:** Azure Storage Queues (`Azure.Storage.Queues`)
* **Base de Datos:** SQL Server
* **Patrones & Prácticas:** Async/Await, Logging, Inyección de Dependencias, Manejo Seguro de Cadenas de Conexión.

---

## 🏗️ Arquitectura General

```text
[ Azure Storage Queue ] ──(Async Reader)──> [ EsavDoc.Validar.RegistroBD ] ──(Persist)──> [ SQL Server ]
