<?php

namespace Database\Seeders;

use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class CategorieSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        DB::table('categories')->insert([
            'cat_nom' => Str::random(10), //chaine de 10 caractères aléatoires
            'cat_description' => Str::random(10), //chaine de 10 caractères aléatoires
            'created_at' => now()->format('Y-m-d H:i:s'), //date et heure actuelles
            'updated_at' => now()->format('Y-m-d H:i:s'), //date et heure actuelles
        ]);
    }
}
