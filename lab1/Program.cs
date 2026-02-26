using lab1;

using System;

class Program
{

    static void Main()
    {
        // 1. Создание филиала
        var branch = new LibraryBranch(1, "Центральная библиотека", "ул. Ленина, 1", "+7(123)456-78-90");

        // 2. Создание категории
        var category = new Category(1, "Фантастика", "Книги в жанре научной фантастики");

        // 3. Создание издательства
        var publisher = new Publisher(1, "АСТ", "Москва, ул. Звездная, 5", "+7(495)123-45-67");

        // 4. Добавление книги
        var book = new Book(1, "1984", "Джордж Оруэлл", "978-5-17-123456-7", 1949, publisher.Name, category.Name);

        // 5. Добавление инвентарного экземпляра
        var inventoryItem = new InventoryItem(1, book.Id, branch.Id, DateTime.Now.AddDays(-30));

        // 6. Регистрация читателя
        var reader = new Reader(1, "Иванов Иван Иванович", new DateTime(1990, 5, 15),
                                "г. Москва, ул. Тверская, д.10, кв.5", "+7(999)123-45-67", "ivanov@mail.ru");

        // 7. Приём на работу библиотекаря
        var librarian = new Librarian(1, "Петрова Анна Сергеевна", new DateTime(2020, 3, 1), "старший библиотекарь");

        // 8. Выдача книги читателю (создание записи о выдаче)
        var loan = new Loan(1, book.Id, reader.Id, librarian.Id, DateTime.Now, 14); // на 14 дней

        // Изменение статуса инвентарного экземпляра
        inventoryItem.ChangeStatus(BookStatus.Loaned);

        Console.WriteLine($"Книга \"{book.Title}\" выдана читателю {reader.FullName}. Срок возврата: {loan.DueDate:d}");

        // 9. Через некоторое время книга возвращается
        loan.ReturnBook();
        inventoryItem.ChangeStatus(BookStatus.Available);
        Console.WriteLine($"Книга возвращена {loan.ReturnDate:d}. Статус выдачи: {loan.Status}");

        // 10. Начисление штрафа за предыдущую просрочку (гипотетически)
        var fine = new Fine(1, reader.Id, 150.00m, "Просрочка возврата книги более 10 дней");
        Console.WriteLine($"Читателю {reader.FullName} начислен штраф: {fine.Amount} руб. за '{fine.Reason}'");

        // Оплата штрафа
        fine.Pay();
        Console.WriteLine($"Штраф оплачен: {fine.PaidDate:d}");

        // 11. Бронирование книги
        var reservation = new Reservation(1, book.Id, reader.Id);
        Console.WriteLine($"Читатель {reader.FullName} забронировал книгу. Статус: {reservation.Status}");

        // 12. Отмена бронирования
        reservation.Cancel();
        Console.WriteLine($"Бронирование отменено. Статус: {reservation.Status}");
    }
}