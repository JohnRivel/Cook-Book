using CookBook.Models;

namespace CookBook.Data
{
    public static class StaticData
    {
        private static readonly object _lock = new();
        private static int _nextRecipeId = 1;

        public static List<User> Users { get; } = new()
        {
            new User { Username = "admin", Password = "admin123", DisplayName = "Admin" },
            new User { Username = "chef", Password = "chef123", DisplayName = "Chef Maria" }
        };

        public static List<Recipe> Recipes { get; } = new();

        static StaticData()
        {
            Add(new Recipe
            {
                Title = "Fluffy Pancakes",
                Description = "Classic light and fluffy breakfast pancakes.",
                Ingredients = "2 cups flour\n2 eggs\n1.5 cups milk\n2 tbsp sugar\n2 tsp baking powder\nPinch of salt",
                Instructions = "1. Mix dry ingredients.\n2. Whisk in eggs and milk.\n3. Cook on a greased griddle until bubbles form, then flip.",
                Category = RecipeCategory.Breakfast,
                PrepTimeMinutes = 15,
                Servings = 4,
                CreatedBy = "admin"
            });
            Add(new Recipe
            {
                Title = "Grilled Chicken Caesar Salad",
                Description = "A light, protein-packed lunch.",
                Ingredients = "2 chicken breasts\nRomaine lettuce\nCaesar dressing\nParmesan\nCroutons",
                Instructions = "1. Grill chicken and slice.\n2. Toss lettuce with dressing.\n3. Top with chicken, parmesan, and croutons.",
                Category = RecipeCategory.Lunch,
                PrepTimeMinutes = 20,
                Servings = 2,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Spaghetti Bolognese",
                Description = "Hearty Italian dinner classic.",
                Ingredients = "500g ground beef\n1 onion\n2 cloves garlic\n1 can crushed tomatoes\n400g spaghetti",
                Instructions = "1. Brown the beef with onion and garlic.\n2. Add tomatoes and simmer 30 min.\n3. Serve over cooked spaghetti.",
                Category = RecipeCategory.Dinner,
                PrepTimeMinutes = 45,
                Servings = 4,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Chocolate Lava Cake",
                Description = "Warm cake with a gooey molten center.",
                Ingredients = "200g dark chocolate\n200g butter\n4 eggs\n100g sugar\n60g flour",
                Instructions = "1. Melt chocolate and butter.\n2. Whisk in eggs and sugar, then flour.\n3. Bake at 200C for 10-12 minutes.",
                Category = RecipeCategory.Dessert,
                PrepTimeMinutes = 25,
                Servings = 4,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Avocado Toast with Poached Egg",
                Description = "Creamy avocado and a runny poached egg on toasted sourdough.",
                Ingredients = "2 slices sourdough bread\n1 ripe avocado\n2 eggs\n1 tsp vinegar\nChili flakes\nSalt and pepper",
                Instructions = "1. Toast the bread.\n2. Mash avocado and spread on toast.\n3. Simmer water with vinegar, swirl, and poach eggs 3 minutes.\n4. Top toast with egg, season with chili flakes, salt, and pepper.",
                Category = RecipeCategory.Breakfast,
                PrepTimeMinutes = 15,
                Servings = 2,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Overnight Oats with Berries",
                Description = "No-cook make-ahead breakfast, ready when you wake up.",
                Ingredients = "1 cup rolled oats\n1 cup milk\n1/2 cup yogurt\n1 tbsp honey\nMixed berries",
                Instructions = "1. Stir oats, milk, yogurt, and honey together in a jar.\n2. Refrigerate overnight.\n3. Top with berries before serving.",
                Category = RecipeCategory.Breakfast,
                PrepTimeMinutes = 10,
                Servings = 2,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Turkey Club Sandwich",
                Description = "A stacked classic with crispy bacon and fresh veggies.",
                Ingredients = "3 slices bread, toasted\n4 slices turkey breast\n2 strips bacon\nLettuce\nTomato slices\nMayonnaise",
                Instructions = "1. Cook bacon until crisp.\n2. Toast bread and spread mayonnaise.\n3. Layer turkey, bacon, lettuce, and tomato between the slices.\n4. Cut diagonally and serve.",
                Category = RecipeCategory.Lunch,
                PrepTimeMinutes = 15,
                Servings = 1,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Quinoa Buddha Bowl",
                Description = "A colorful, veggie-packed bowl with a lemon-tahini dressing.",
                Ingredients = "1 cup cooked quinoa\n1/2 cup chickpeas\nHandful spinach\n1/2 cucumber, diced\n1 carrot, shredded\n2 tbsp tahini\n1 lemon, juiced",
                Instructions = "1. Arrange quinoa, chickpeas, spinach, cucumber, and carrot in a bowl.\n2. Whisk tahini with lemon juice and a splash of water.\n3. Drizzle dressing over the bowl and serve.",
                Category = RecipeCategory.Lunch,
                PrepTimeMinutes = 20,
                Servings = 2,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Garlic Butter Salmon",
                Description = "Pan-seared salmon finished in a garlicky herb butter.",
                Ingredients = "2 salmon fillets\n3 tbsp butter\n3 cloves garlic, minced\n1 tbsp lemon juice\nFresh parsley\nSalt and pepper",
                Instructions = "1. Season salmon with salt and pepper.\n2. Sear skin-side down in a hot pan for 4 minutes.\n3. Flip, add butter and garlic, and baste for 3 minutes.\n4. Finish with lemon juice and parsley.",
                Category = RecipeCategory.Dinner,
                PrepTimeMinutes = 20,
                Servings = 2,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Vegetable Stir-Fry",
                Description = "Quick, crunchy stir-fry with a savory garlic-soy sauce.",
                Ingredients = "2 cups mixed vegetables (broccoli, bell pepper, carrot)\n2 cloves garlic\n1 tbsp ginger\n3 tbsp soy sauce\n1 tbsp sesame oil\n1 tsp cornstarch",
                Instructions = "1. Heat sesame oil in a wok over high heat.\n2. Add garlic and ginger, stir 30 seconds.\n3. Add vegetables and stir-fry 4-5 minutes.\n4. Mix soy sauce with cornstarch and a splash of water, pour in, and toss until glossy.",
                Category = RecipeCategory.Dinner,
                PrepTimeMinutes = 20,
                Servings = 3,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Classic Tiramisu",
                Description = "Layered coffee-soaked ladyfingers with mascarpone cream.",
                Ingredients = "24 ladyfingers\n1 cup strong coffee, cooled\n3 egg yolks\n1/2 cup sugar\n250g mascarpone\n1 cup whipped cream\nCocoa powder",
                Instructions = "1. Whisk egg yolks and sugar until pale, then fold in mascarpone and whipped cream.\n2. Dip ladyfingers briefly in coffee and layer in a dish.\n3. Spread cream mixture over the layer; repeat.\n4. Dust with cocoa and chill at least 4 hours.",
                Category = RecipeCategory.Dessert,
                PrepTimeMinutes = 40,
                Servings = 6,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "No-Bake Cheesecake Cups",
                Description = "Creamy individual cheesecakes with a buttery biscuit base.",
                Ingredients = "1 cup crushed digestive biscuits\n4 tbsp melted butter\n250g cream cheese\n1/3 cup sugar\n1 cup whipped cream\n1 tsp vanilla extract",
                Instructions = "1. Mix biscuits with melted butter and press into cups.\n2. Beat cream cheese, sugar, and vanilla until smooth.\n3. Fold in whipped cream.\n4. Spoon over the biscuit base and chill for 2 hours.",
                Category = RecipeCategory.Dessert,
                PrepTimeMinutes = 20,
                Servings = 4,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Veggie Breakfast Burrito",
                Description = "Scrambled eggs, peppers, and cheese wrapped in a warm tortilla.",
                Ingredients = "4 eggs\n1/2 bell pepper, diced\n1/4 onion, diced\n1/2 cup shredded cheese\n2 large tortillas\nSalsa",
                Instructions = "1. Saute pepper and onion until soft.\n2. Add whisked eggs and scramble.\n3. Stir in cheese until melted.\n4. Fill tortillas, roll tightly, and serve with salsa.",
                Category = RecipeCategory.Breakfast,
                PrepTimeMinutes = 15,
                Servings = 2,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Greek Yogurt Pancakes",
                Description = "Protein-packed pancakes that stay light and fluffy.",
                Ingredients = "1 cup flour\n1 cup Greek yogurt\n2 eggs\n1 tsp baking powder\n1 tbsp honey",
                Instructions = "1. Whisk yogurt, eggs, and honey together.\n2. Fold in flour and baking powder until just combined.\n3. Cook spoonfuls on a hot greased pan until golden on both sides.",
                Category = RecipeCategory.Breakfast,
                PrepTimeMinutes = 15,
                Servings = 3,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Caprese Sandwich",
                Description = "Fresh mozzarella, tomato, and basil with a balsamic drizzle.",
                Ingredients = "1 baguette\nFresh mozzarella\n2 tomatoes, sliced\nFresh basil leaves\nBalsamic glaze\nOlive oil",
                Instructions = "1. Slice baguette and drizzle with olive oil.\n2. Layer mozzarella, tomato, and basil.\n3. Drizzle with balsamic glaze and close the sandwich.",
                Category = RecipeCategory.Lunch,
                PrepTimeMinutes = 10,
                Servings = 2,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Chicken Tortilla Soup",
                Description = "A zesty, warming soup topped with crunchy tortilla strips.",
                Ingredients = "2 cups shredded cooked chicken\n1 can diced tomatoes\n4 cups chicken broth\n1 cup corn\n1 tsp cumin\nTortilla strips\nLime wedges",
                Instructions = "1. Simmer broth, tomatoes, corn, and cumin for 10 minutes.\n2. Add shredded chicken and heat through.\n3. Serve topped with tortilla strips and a squeeze of lime.",
                Category = RecipeCategory.Lunch,
                PrepTimeMinutes = 25,
                Servings = 4,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Beef Tacos",
                Description = "Seasoned ground beef tacos with fresh toppings.",
                Ingredients = "500g ground beef\n1 packet taco seasoning\n8 taco shells\nShredded lettuce\nDiced tomato\nShredded cheese\nSour cream",
                Instructions = "1. Brown the beef and stir in taco seasoning with a splash of water.\n2. Simmer 5 minutes.\n3. Fill taco shells with beef and desired toppings.",
                Category = RecipeCategory.Dinner,
                PrepTimeMinutes = 25,
                Servings = 4,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Creamy Mushroom Risotto",
                Description = "Slow-stirred rice in a rich parmesan and mushroom sauce.",
                Ingredients = "1.5 cups arborio rice\n300g mushrooms, sliced\n4 cups warm vegetable broth\n1/2 cup white wine\n1/2 cup grated parmesan\n1 onion, diced",
                Instructions = "1. Saute onion and mushrooms until golden.\n2. Add rice and toast for 1 minute, then deglaze with wine.\n3. Add broth one ladle at a time, stirring until absorbed, about 20 minutes.\n4. Stir in parmesan and serve.",
                Category = RecipeCategory.Dinner,
                PrepTimeMinutes = 35,
                Servings = 4,
                CreatedBy = "admin"
            });

            Add(new Recipe
            {
                Title = "Banana Bread",
                Description = "Moist, sweet bread packed with ripe banana flavor.",
                Ingredients = "3 ripe bananas, mashed\n1/3 cup melted butter\n1 tsp baking soda\n3/4 cup sugar\n1 egg\n1.5 cups flour",
                Instructions = "1. Mix mashed bananas with melted butter.\n2. Stir in baking soda, sugar, and egg.\n3. Fold in flour until just combined.\n4. Pour into a loaf pan and bake at 175C for 55 minutes.",
                Category = RecipeCategory.Dessert,
                PrepTimeMinutes = 15,
                Servings = 8,
                CreatedBy = "chef"
            });
            Add(new Recipe
            {
                Title = "Strawberry Shortcake",
                Description = "Buttery biscuits layered with whipped cream and fresh strawberries.",
                Ingredients = "2 cups flour\n1/3 cup sugar\n1/2 cup cold butter\n2/3 cup milk\n2 cups sliced strawberries\n1 cup whipped cream",
                Instructions = "1. Cut butter into flour and sugar until crumbly.\n2. Stir in milk to form a dough and shape into biscuits.\n3. Bake at 200C for 15 minutes until golden.\n4. Split biscuits and layer with strawberries and whipped cream.",
                Category = RecipeCategory.Dessert,
                PrepTimeMinutes = 30,
                Servings = 6,
                CreatedBy = "admin"
            });
        }

        public static Recipe Add(Recipe recipe)
        {
            lock (_lock)
            {
                recipe.Id = _nextRecipeId++;
                Recipes.Add(recipe);
                return recipe;
            }
        }

        public static bool Update(Recipe updated)
        {
            lock (_lock)
            {
                var existing = Recipes.FirstOrDefault(r => r.Id == updated.Id);
                if (existing == null) return false;

                existing.Title = updated.Title;
                existing.Description = updated.Description;
                existing.Ingredients = updated.Ingredients;
                existing.Instructions = updated.Instructions;
                existing.Category = updated.Category;
                existing.PrepTimeMinutes = updated.PrepTimeMinutes;
                existing.Servings = updated.Servings;
                return true;
            }
        }

        public static bool Delete(int id)
        {
            lock (_lock)
            {
                var existing = Recipes.FirstOrDefault(r => r.Id == id);
                if (existing == null) return false;
                Recipes.Remove(existing);
                return true;
            }
        }

        public static User? ValidateLogin(string username, string password)
        {
            return Users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
        }
    }
}
