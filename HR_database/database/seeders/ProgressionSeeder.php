<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class ProgressionSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        // Récupérer les IDs existants dans la table `clients`
        $clientIds = DB::table('clients')->pluck('cli_id')->toArray();

        // Ici on verifie que les foreign keys ont bien été créées au paravant
        // Si la table clients ne contient aucun enregistrement, on affiche un message d'erreur
        if (empty($clientIds)) {
            $this->command->error('La table clients ne contient aucun enregistrement.');
            return;
        }

        DB::table('progressions')->insert([
            'pro_date' => now()->format('Y-m-d'), // Utiliser une date valide
            'pro_indicateur' => Str::random(10), // Utiliser une valeur aléatoire de 10 caractères
            'pro_valeur' => rand(1, 100), // Valeur aléatoire entre 1 et 100
            'pro_temps' => now()->format('H:i:s'), // Utiliser une heure valide
            'pro_cli_id' => $clientIds[array_rand($clientIds)], // ID aléatoire mais valide de `clients`
            'created_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
            'updated_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
        ]);
    }
}

