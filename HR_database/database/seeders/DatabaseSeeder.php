<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class DatabaseSeeder extends Seeder
{
    
    /**
     * Seed the application's database.
     *
     * @return void
     */
    public function run()
    {
        //appel de tous les Seeders
        $this->call(UserSeeder::class);
        $this->call(CategorieSeeder::class);
        $this->call(ClientSeeder::class);
        $this->call(EntraineurSeeder::class);
        $this->call(PlanSeeder::class);
        $this->call(ObjectifSeeder::class);
        $this->call(PaiementSeeder::class);
        $this->call(ProgressionSeeder::class);
        $this->call(ExerciceSeeder::class);
        $this->call(CommentaireSeeder::class);

    }
}
