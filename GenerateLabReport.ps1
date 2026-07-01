$ErrorActionPreference = 'Stop'

$root = 'C:\Users\BroCOMP\Documents\трзбд'
$outDir = Join-Path $root 'Отчет'
$tempDir = Join-Path $root 'DocxBuild'
$docxPath = Join-Path $outDir 'Отчет_лабораторная_работа_9.docx'

if (Test-Path -LiteralPath $tempDir) {
    Remove-Item -LiteralPath $tempDir -Recurse -Force
}

New-Item -ItemType Directory -Force -Path $outDir | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $tempDir '_rels') | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $tempDir 'word') | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $tempDir 'word\_rels') | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $tempDir 'docProps') | Out-Null

function Escape-XmlText {
    param([string]$Text)
    return [System.Security.SecurityElement]::Escape($Text)
}

function New-ParagraphXml {
    param(
        [string]$Text,
        [string]$Style = 'Normal'
    )

    $escaped = Escape-XmlText $Text
    return @"
<w:p><w:pPr><w:pStyle w:val="$Style"/></w:pPr><w:r><w:t xml:space="preserve">$escaped</w:t></w:r></w:p>
"@
}

function New-CodeParagraphXml {
    param([string]$Text)

    $escaped = Escape-XmlText $Text
    return @"
<w:p><w:pPr><w:pStyle w:val="Code"/></w:pPr><w:r><w:rPr><w:rFonts w:ascii="Consolas" w:hAnsi="Consolas" w:cs="Consolas"/><w:sz w:val="19"/></w:rPr><w:t xml:space="preserve">$escaped</w:t></w:r></w:p>
"@
}

function New-BulletXml {
    param([string]$Text)

    $escaped = Escape-XmlText $Text
    return @"
<w:p><w:pPr><w:pStyle w:val="ListParagraph"/><w:numPr><w:ilvl w:val="0"/><w:numId w:val="1"/></w:numPr></w:pPr><w:r><w:t xml:space="preserve">$escaped</w:t></w:r></w:p>
"@
}

$body = New-Object System.Collections.Generic.List[string]

$body.Add((New-ParagraphXml 'Лабораторная работа 9' 'Title'))
$body.Add((New-ParagraphXml 'Разработка прикладного программного обеспечения с помощью Microsoft Visual Studio на языке C#' 'Subtitle'))
$body.Add((New-ParagraphXml 'Тема: клиентское Windows Forms приложение для работы с базой данных поставок' 'Normal'))
$body.Add((New-ParagraphXml ' '))

$body.Add((New-ParagraphXml '1. Цель работы' 'Heading1'))
$body.Add((New-ParagraphXml 'Цель работы - разработать прикладное программное обеспечение с графическим интерфейсом Windows Forms, подключить его к базе данных Microsoft SQL Server, реализовать формы для просмотра и редактирования данных, а также сформировать отчеты по поставкам.' 'Normal'))

$body.Add((New-ParagraphXml '2. Использованные средства' 'Heading1'))
$body.Add((New-BulletXml 'Microsoft Visual Studio / .NET SDK.'))
$body.Add((New-BulletXml 'Язык программирования C#.'))
$body.Add((New-BulletXml 'Windows Forms, MDI-интерфейс, MenuStrip, DataGridView, BindingNavigator.'))
$body.Add((New-BulletXml 'Microsoft SQL Server, база данных delivery.'))
$body.Add((New-BulletXml 'Пакет Microsoft.Data.SqlClient для подключения приложения к SQL Server.'))

$body.Add((New-ParagraphXml '3. Создание базы данных' 'Heading1'))
$body.Add((New-ParagraphXml 'Для выполнения лабораторной работы была создана база данных delivery. В ней подготовлены таблицы, необходимые для работы приложения: Поставщики, ФизическиеЛица, ЮридическиеЛица, Договоры, Товары и Поставлено.' 'Normal'))
$body.Add((New-ParagraphXml 'Также созданы хранимые процедуры sp_dgvr_sum, sp_dgvr_sum1, sp_dgvr_agr и sumDgvr. Они используются для формирования отчетов и расчета итоговых данных по договору.' 'Normal'))

$body.Add((New-ParagraphXml 'Основные таблицы базы данных:' 'Heading2'))
$body.Add((New-BulletXml 'Поставщики - общие сведения о поставщиках.'))
$body.Add((New-BulletXml 'ФизическиеЛица - сведения о поставщиках-физических лицах.'))
$body.Add((New-BulletXml 'ЮридическиеЛица - сведения о поставщиках-юридических лицах.'))
$body.Add((New-BulletXml 'Договоры - договоры на поставку продукции.'))
$body.Add((New-BulletXml 'Товары - справочник товаров.'))
$body.Add((New-BulletXml 'Поставлено - состав поставок по договорам.'))

$body.Add((New-ParagraphXml '4. Создание приложения' 'Heading1'))
$body.Add((New-ParagraphXml 'Был создан проект Windows Forms Application с именем WindowsFormsApplication1. Главная форма приложения получила название Поставки. Для нее установлено свойство IsMdiContainer = true, что позволяет открывать дочерние формы внутри основного окна.' 'Normal'))
$body.Add((New-ParagraphXml 'На главную форму добавлено меню с пунктами Данные, Отчеты и Выход. В пункте Данные размещены подпункты Поставщики и Поставки товаров. В пункте Отчеты размещены пункты для формирования отчетов по договорам и поставкам.' 'Normal'))

$body.Add((New-ParagraphXml 'Фрагмент обработчика выхода из приложения:' 'Heading2'))
$body.Add((New-CodeParagraphXml 'private void exitMenuItem_Click(object sender, EventArgs e)'))
$body.Add((New-CodeParagraphXml '{'))
$body.Add((New-CodeParagraphXml '    Application.Exit();'))
$body.Add((New-CodeParagraphXml '}'))

$body.Add((New-ParagraphXml '5. Подключение к базе данных' 'Heading1'))
$body.Add((New-ParagraphXml 'Для подключения к SQL Server в проект добавлен файл AppDatabase.cs. В нем хранится единая строка подключения, используемая всеми формами приложения.' 'Normal'))
$body.Add((New-CodeParagraphXml 'internal static class AppDatabase'))
$body.Add((New-CodeParagraphXml '{'))
$body.Add((New-CodeParagraphXml '    public const string ConnectionString ='))
$body.Add((New-CodeParagraphXml '        "Server=localhost;Database=delivery;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";'))
$body.Add((New-CodeParagraphXml '}'))

$body.Add((New-ParagraphXml '6. Формы для работы со справочниками' 'Heading1'))
$body.Add((New-ParagraphXml 'Для работы с данными поставщиков созданы формы SuppliersForm, PhysicalPersonsForm и LegalEntitiesForm. Формы используют DataGridView для отображения данных, BindingSource для связывания таблицы с интерфейсом и SqlDataAdapter для загрузки и сохранения изменений в SQL Server.' 'Normal'))
$body.Add((New-BulletXml 'SuppliersForm отображает общие сведения из таблицы Поставщики.'))
$body.Add((New-BulletXml 'PhysicalPersonsForm отображает таблицу ФизическиеЛица. Для поля КодПоставщика используется выпадающий список существующих поставщиков.'))
$body.Add((New-BulletXml 'LegalEntitiesForm отображает таблицу ЮридическиеЛица. Для поля КодПоставщика также используется выпадающий список.'))

$body.Add((New-ParagraphXml 'Фрагмент сохранения изменений на форме:' 'Heading2'))
$body.Add((New-CodeParagraphXml 'Validate();'))
$body.Add((New-CodeParagraphXml 'suppliersBindingSource.EndEdit();'))
$body.Add((New-CodeParagraphXml 'suppliersAdapter?.Update(suppliersTable);'))
$body.Add((New-CodeParagraphXml 'MessageBox.Show("Изменения сохранены.");'))

$body.Add((New-ParagraphXml '7. Форма Поставки товаров' 'Heading1'))
$body.Add((New-ParagraphXml 'Форма DeliveriesForm предназначена для работы с договорами и составом поставок. Она содержит вкладки Список договоров, Новый договор и Список товаров.' 'Normal'))
$body.Add((New-BulletXml 'На вкладке Список договоров отображаются данные таблицы Договоры. Пользователь может редактировать, сохранять и удалять договоры.'))
$body.Add((New-BulletXml 'На вкладке Новый договор пользователь вводит номер договора, дату, поставщика и комментарий.'))
$body.Add((New-BulletXml 'На вкладке Список товаров отображаются товары выбранного договора. Пользователь может добавлять и удалять товары.'))
$body.Add((New-BulletXml 'Итоги по договору рассчитываются с помощью хранимой процедуры sumDgvr.'))

$body.Add((New-ParagraphXml 'Фрагмент вызова хранимой процедуры для расчета итогов:' 'Heading2'))
$body.Add((New-CodeParagraphXml 'using var command = new SqlCommand("dbo.sumDgvr", connection)'))
$body.Add((New-CodeParagraphXml '{'))
$body.Add((New-CodeParagraphXml '    CommandType = CommandType.StoredProcedure'))
$body.Add((New-CodeParagraphXml '};'))
$body.Add((New-CodeParagraphXml 'command.Parameters.Add("@dgvrNumber", SqlDbType.Int).Value = contractNumber.Value;'))
$body.Add((New-CodeParagraphXml 'var quantityParameter = command.Parameters.Add("@Kolvo", SqlDbType.Int);'))
$body.Add((New-CodeParagraphXml 'quantityParameter.Direction = ParameterDirection.Output;'))
$body.Add((New-CodeParagraphXml 'var amountParameter = command.Parameters.Add("@summa", SqlDbType.Money);'))
$body.Add((New-CodeParagraphXml 'amountParameter.Direction = ParameterDirection.Output;'))

$body.Add((New-ParagraphXml '8. Отчеты' 'Heading1'))
$body.Add((New-ParagraphXml 'В оригинальной методике используется Crystal Reports. В созданном приложении реализован функциональный аналог отчетов с помощью формы ReportViewerForm. Данные отчетов загружаются из хранимых процедур и отображаются в DataGridView. Дополнительно реализован расчет итогов и экспорт отчета в CSV.' 'Normal'))
$body.Add((New-BulletXml 'Отчет Договоры использует процедуру sp_dgvr_sum.'))
$body.Add((New-BulletXml 'Отчет Договоры (номера больше 2) использует процедуру sp_dgvr_sum1.'))
$body.Add((New-BulletXml 'Форма Отчеты по поставкам позволяет вводить номер договора или период дат и формировать отчет по параметрам.'))
$body.Add((New-BulletXml 'Отчет за период использует процедуру sp_dgvr_agr.'))

$body.Add((New-ParagraphXml 'Фрагмент загрузки отчета:' 'Heading2'))
$body.Add((New-CodeParagraphXml 'using var command = new SqlCommand(procedureName, connection)'))
$body.Add((New-CodeParagraphXml '{'))
$body.Add((New-CodeParagraphXml '    CommandType = CommandType.StoredProcedure'))
$body.Add((New-CodeParagraphXml '};'))
$body.Add((New-CodeParagraphXml 'using var adapter = new SqlDataAdapter(command);'))
$body.Add((New-CodeParagraphXml 'adapter.Fill(reportTable);'))

$body.Add((New-ParagraphXml '9. Проверка работоспособности' 'Heading1'))
$body.Add((New-ParagraphXml 'Проект был собран командой dotnet build. Сборка завершилась успешно, ошибок и предупреждений нет. База данных содержит тестовые записи, поэтому после запуска приложения формы и отчеты отображают данные.' 'Normal'))

$body.Add((New-ParagraphXml '10. Скриншоты для вставки в отчет' 'Heading1'))
$body.Add((New-ParagraphXml 'Ниже приведен список скриншотов в формате "мы сделали" и "скриншот такой". Эти подписи можно использовать непосредственно под рисунками в отчете.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 1. Главная форма приложения' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали главную форму приложения с названием Поставки. На форме размещено главное меню с пунктами Данные, Отчеты и Выход. Форма является MDI-контейнером, поэтому остальные окна приложения открываются внутри нее.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыто главное окно Поставки, сверху видны пункты меню Данные, Отчеты, Выход.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 2. Меню работы с поставщиками' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали меню для перехода к формам поставщиков. В пункте Данные создан подпункт Поставщики, а внутри него размещены пункты Общие сведения, Физические лица и Юридические лица.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: раскрыто меню Данные -> Поставщики, видны пункты Общие сведения, Физические лица, Юридические лица.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 3. Форма общих сведений о поставщиках' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали форму Поставщики для просмотра и редактирования таблицы Поставщики. На форме отображаются код поставщика, адрес и примечание. Изменения можно сохранить в базу данных с помощью кнопки Сохранить.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыта форма Поставщики, в таблице видны записи из базы данных, сверху есть кнопка Сохранить.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 4. Форма физических лиц' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали форму Физические лица для работы с поставщиками-физическими лицами. Для поля Код поставщика используется выпадающий список, чтобы пользователь выбирал существующего поставщика, а не вводил код вручную.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыта форма Физические лица, в таблице видны фамилия, имя, отчество и номер свидетельства; в столбце Код поставщика раскрыт или виден выпадающий список.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 5. Форма юридических лиц' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали форму Юридические лица для работы с организациями-поставщиками. Форма позволяет просматривать и изменять название организации, ИНН и телефон. Код поставщика выбирается из списка.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыта форма Юридические лица, в таблице видны записи организаций и кнопка Сохранить.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 6. Форма поставок товаров: список договоров' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали форму Поставки товаров. На вкладке Список договоров отображаются договоры на поставку: номер, дата, поставщик и комментарий. Поставщик выбирается из выпадающего списка.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыта форма Поставки товаров, активна вкладка Список договоров, в таблице видны договоры и кнопки Сохранить, Удалить договор.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 7. Добавление нового договора' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали вкладку Новый договор. На ней пользователь вводит номер договора, дату, выбирает поставщика и указывает комментарий. После нажатия кнопки Добавить договор запись добавляется в таблицу Договоры.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыта вкладка Новый договор, заполнены поля номера договора, даты, поставщика и комментария, видна кнопка Добавить договор.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 8. Список товаров по договору' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали вкладку Список товаров. Она показывает товары, относящиеся к выбранному договору. Пользователь может выбрать товар из справочника, указать количество и цену, а затем добавить товар в поставку.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыта вкладка Список товаров, в таблице видны товары выбранного договора, ниже расположены поля Товар, Количество, Цена и кнопка Добавить товар.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 9. Расчет итогов по договору' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали расчет итоговых данных по выбранному договору. Приложение вызывает хранимую процедуру sumDgvr и выводит общее количество единиц товара и общую сумму поставки.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: на вкладке Список товаров выбран договор, а внизу формы заполнены поля Всего единиц и Сумма поставки.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 10. Отчет по всем договорам' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали отчет Договоры. Он формируется на основе хранимой процедуры sp_dgvr_sum и показывает номер договора, дату, количество поставленных единиц и сумму поставки.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыт пункт Отчеты -> Договоры, на форме отчета видна таблица договоров и строка итогов внизу.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 11. Отчет с параметром по номеру договора' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали отчет Договоры (номера больше 2). Он использует хранимую процедуру sp_dgvr_sum1 и выводит только те договоры, номера которых больше заданного значения.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыт отчет Договоры (номера больше 2), в таблице отсутствуют договоры с номерами 1 и 2.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 12. Форма параметров отчетов' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали форму Отчеты по поставкам. В ней пользователь может ввести номер договора или выбрать период дат, после чего приложение формирует соответствующий отчет.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: открыта форма Отчеты по поставкам, видны поле Номер договора, два календарных поля и кнопки формирования отчетов.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 13. Отчет за период дат' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали отчет по договорам за указанный период времени. Он использует хранимую процедуру sp_dgvr_agr и выводит договоры, дата заключения которых попадает в выбранный диапазон.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: выбран период, например с 03.09.1999 по 30.09.1999, открыт отчет с договорами за этот период.' 'Normal'))

$body.Add((New-ParagraphXml 'Скриншот 14. Экспорт отчета' 'Heading2'))
$body.Add((New-ParagraphXml 'Мы сделали экспорт отчета в CSV. Это позволяет сохранить сформированный отчет во внешний файл и открыть его в табличном редакторе.' 'Normal'))
$body.Add((New-ParagraphXml 'Скриншот такой: на форме отчета видна кнопка Экспорт CSV или показан сохраненный CSV-файл с данными отчета.' 'Normal'))

$body.Add((New-ParagraphXml '11. Вывод' 'Heading1'))
$body.Add((New-ParagraphXml 'В ходе лабораторной работы было разработано Windows Forms приложение для работы с базой данных поставок. Реализованы подключение к SQL Server, формы просмотра и редактирования данных, работа с договорами и товарами, расчет итогов по поставкам, а также формирование отчетов по хранимым процедурам.' 'Normal'))

$bodyXml = [string]::Join("`r`n", $body)

$contentTypes = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
  <Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/>
  <Override PartName="/word/numbering.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.numbering+xml"/>
  <Override PartName="/docProps/core.xml" ContentType="application/vnd.openxmlformats-package.core-properties+xml"/>
  <Override PartName="/docProps/app.xml" ContentType="application/vnd.openxmlformats-officedocument.extended-properties+xml"/>
</Types>
'@

$rels = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties" Target="docProps/core.xml"/>
  <Relationship Id="rId3" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties" Target="docProps/app.xml"/>
</Relationships>
'@

$documentRels = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/numbering" Target="numbering.xml"/>
</Relationships>
'@

$styles = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:style w:type="paragraph" w:default="1" w:styleId="Normal">
    <w:name w:val="Normal"/>
    <w:pPr><w:spacing w:after="120"/></w:pPr>
    <w:rPr><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman"/><w:sz w:val="28"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Title">
    <w:name w:val="Title"/>
    <w:pPr><w:jc w:val="center"/><w:spacing w:after="240"/></w:pPr>
    <w:rPr><w:b/><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman"/><w:sz w:val="36"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Subtitle">
    <w:name w:val="Subtitle"/>
    <w:pPr><w:jc w:val="center"/><w:spacing w:after="240"/></w:pPr>
    <w:rPr><w:b/><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman"/><w:sz w:val="30"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Heading1">
    <w:name w:val="heading 1"/>
    <w:pPr><w:spacing w:before="240" w:after="120"/></w:pPr>
    <w:rPr><w:b/><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman"/><w:sz w:val="32"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Heading2">
    <w:name w:val="heading 2"/>
    <w:pPr><w:spacing w:before="160" w:after="80"/></w:pPr>
    <w:rPr><w:b/><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman"/><w:sz w:val="28"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="ListParagraph">
    <w:name w:val="List Paragraph"/>
    <w:pPr><w:ind w:left="720" w:hanging="360"/><w:spacing w:after="80"/></w:pPr>
    <w:rPr><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman"/><w:sz w:val="28"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Code">
    <w:name w:val="Code"/>
    <w:pPr><w:spacing w:after="0"/><w:ind w:left="360"/></w:pPr>
    <w:rPr><w:rFonts w:ascii="Consolas" w:hAnsi="Consolas" w:cs="Consolas"/><w:sz w:val="19"/></w:rPr>
  </w:style>
</w:styles>
'@

$numbering = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:numbering xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:abstractNum w:abstractNumId="0">
    <w:lvl w:ilvl="0">
      <w:start w:val="1"/>
      <w:numFmt w:val="bullet"/>
      <w:lvlText w:val="•"/>
      <w:lvlJc w:val="left"/>
      <w:pPr><w:ind w:left="720" w:hanging="360"/></w:pPr>
    </w:lvl>
  </w:abstractNum>
  <w:num w:numId="1"><w:abstractNumId w:val="0"/></w:num>
</w:numbering>
'@

$document = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:body>
$bodyXml
    <w:sectPr>
      <w:pgSz w:w="11906" w:h="16838"/>
      <w:pgMar w:top="1134" w:right="850" w:bottom="1134" w:left="1134" w:header="708" w:footer="708" w:gutter="0"/>
    </w:sectPr>
  </w:body>
</w:document>
"@

$core = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/" xmlns:dcterms="http://purl.org/dc/terms/" xmlns:dcmitype="http://purl.org/dc/dcmitype/" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <dc:title>Отчет лабораторная работа 9</dc:title>
  <dc:subject>Windows Forms и SQL Server</dc:subject>
  <dc:creator>Codex</dc:creator>
  <cp:lastModifiedBy>Codex</cp:lastModifiedBy>
</cp:coreProperties>
'@

$app = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Properties xmlns="http://schemas.openxmlformats.org/officeDocument/2006/extended-properties" xmlns:vt="http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes">
  <Application>Codex</Application>
</Properties>
'@

[IO.File]::WriteAllText((Join-Path $tempDir '[Content_Types].xml'), $contentTypes, [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $tempDir '_rels\.rels'), $rels, [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $tempDir 'word\_rels\document.xml.rels'), $documentRels, [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $tempDir 'word\document.xml'), $document, [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $tempDir 'word\styles.xml'), $styles, [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $tempDir 'word\numbering.xml'), $numbering, [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $tempDir 'docProps\core.xml'), $core, [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $tempDir 'docProps\app.xml'), $app, [Text.Encoding]::UTF8)

if (Test-Path -LiteralPath $docxPath) {
    Remove-Item -LiteralPath $docxPath -Force
}

$zipPath = Join-Path $outDir 'Отчет_лабораторная_работа_9.zip'
if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}

Compress-Archive -Path (Join-Path $tempDir '*') -DestinationPath $zipPath
Move-Item -LiteralPath $zipPath -Destination $docxPath
Remove-Item -LiteralPath $tempDir -Recurse -Force

Write-Output $docxPath
