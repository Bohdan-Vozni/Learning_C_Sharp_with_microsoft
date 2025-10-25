using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Connections.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client;
using Shop.Data.Models;
using Shop.Migrations;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;

namespace Shop.Data
{
    public class DBObjects
    {
        public static void Initial(AppDBContent content)
        {

            //if (content.Category.Any())
            //{
            //    content.Category.RemoveRange(content.Category);
            //}

            //if (content.Car.Any())
            //{
            //    content.Car.RemoveRange(content.Car);
            //}


            if (!content.Category.Any())
            {
                content.Category.AddRange(Categories.Select(c => c.Value));
            }

            if (!content.Car.Any())
            {
                content.AddRange(
                new Car
                {
                    name = "Tesla",
                    shortDesc = "",
                    img = "/img/teslavodel3.jpg",
                    price = 4500,
                    isFavourite = true,
                    category = Categories["Електромобіль"]
                },

                new Car
                {
                    name = "Tesla",
                    shortDesc = "",
                    img = "/img/teslavodel3.jpg",
                    price = 4500,
                    isFavourite = true,
                    category = Categories["Електромобіль"]
                },

                new Car
                {
                    name = "Audi",
                    shortDesc = "",
                    img = "/img/audirs7.jpg",
                    price = 2500,
                    isFavourite = true,
                    category = Categories["класичний автомобіль"]
                }
                    );
            }

            if (!content.User.Any())
            {
                content.User.AddRange(Users.Select(c => c.Value));
            }

            content.SaveChanges();
        }

        private static Dictionary<string, Category> category;

        public static Dictionary<string, Category> Categories
        {
            get
            {
                if (category == null)
                {
                    var list = new Category[]
                    {
                        new Category {categoryName = "Електромобіль" , desc = " сідан електоромобіль"},
                        new Category {categoryName = "класичний автомобіль" , desc = "з двигуном внутрішнього згорання"}
                    };

                    category = new Dictionary<string, Category>();

                    foreach (var el in list)
                    {
                        category.Add(el.categoryName, el);
                    }
                }

                return category;
            }
        }

        private static Dictionary<string, User> user;

        public static Dictionary<string, User> Users
        {
            get
            {
                if (user == null)
                {
                    var list = new User[]
                    {
                        new User
                        {
                            name = "Bohdan",
                            surname = "Vozni",
                            middlename = "Oleksandrovuch",
                            age = 18,
                            email = "Daster708@ukr.net",
                            phone = "096890073",
                            login = "Bohdan",
                            password = "Bohdan",
                            isAdmin = true,
                        }
                    };

                    user = new Dictionary<string, User>();

                    foreach ( var el in list)
                    {
                        user.Add(el.name, el);
                    }
                }
                return user;
            }
        }


    }
}
