# TRZBD Lab 9

Windows Forms приложение для лабораторной работы по теме поставок товаров с подключением к SQL Server.

## Состав

- `WindowsFormsApplication1/` - C# Windows Forms приложение.
- `create_delivery_database.sql` - скрипт создания и заполнения базы данных `delivery`.
- `GenerateLabReport.ps1` - скрипт генерации отчета.
- `Отчет/Отчет_лабораторная_работа_9.docx` - готовый отчет по лабораторной работе.

## Запуск

1. Выполнить `create_delivery_database.sql` на локальном SQL Server.
2. Открыть `WindowsFormsApplication1/WindowsFormsApplication1.sln` в Visual Studio.
3. Проверить строку подключения в `WindowsFormsApplication1/AppDatabase.cs`.
4. Запустить проект.

По умолчанию используется база:

```text
Server=localhost;Database=delivery;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;
```
