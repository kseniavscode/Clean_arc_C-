using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider service)
        {
            var unitOfWork = service.GetRequiredService<IUnitOfWork>(); 

            await unitOfWork.CreateDataBaseAsync();

            var existingAuthors = await unitOfWork.AuthorRepository.ListAllAsync();
            if (existingAuthors.Any())
            {
                return; 
            }

            var author_1 = new Author("Lia", "Arden", "Russia", "Black-White");
            var author_2 = new Author("Irina", "Kotova", "Russia", "Exmo");

            await unitOfWork.AuthorRepository.AddAsync(author_1);
            await unitOfWork.AuthorRepository.AddAsync(author_2);

            await unitOfWork.SaveAllAsync();


            await unitOfWork.BookRepository.AddAsync(new Book(new BasicInfo("Gold in the dark night", 423), 9.0, author_1.Id, GenreOfBook.romfantasy));
            await unitOfWork.BookRepository.AddAsync(new Book(new BasicInfo("Queen`s blood", 423), 8.7, author_2.Id, GenreOfBook.romfantasy));

            await unitOfWork.SaveAllAsync();
        }
    }
}
