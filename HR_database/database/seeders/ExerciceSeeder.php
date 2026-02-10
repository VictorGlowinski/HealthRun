<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class ExerciceSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        $intensites = ['faible', 'moyenne', 'forte'];
        
        // Récupérer les IDs existants dans les tables `plans` et `categories`
        $planIds = DB::table('plans')->pluck('pla_id')->toArray();
        $categorieIds = DB::table('categories')->pluck('cat_id')->toArray();

       // Ici on verifie que les foreign keys ont bien été créées au paravant
        // Si les tables plans et/ou categories ne contiennent aucun enregistrement, on affiche un message d'erreur
        if (empty($planIds) || empty($categorieIds)) {
            $this->command->error('Les tables plans et/ou categories ne contiennent aucun enregistrement.');
            return;
        }

        DB::table('exercices')->insert([
            'exe_intensite' => $intensites[array_rand($intensites)],
            'exe_date' => now()->format('Y-m-d'), // Utiliser une date valide
            'exe_description' => Str::random(10), // Utiliser une description valide
            'exe_duree' => rand(10, 60), // Utiliser une durée valide en minutes
            'exe_pla_id' => $planIds[array_rand($planIds)], // ID aléatoire mais valide de `plans`
            'exe_cat_id' => $categorieIds[array_rand($categorieIds)], // ID aléatoire mais valide de `categories`
            'created_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
            'updated_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
        ]);
    }
}

