<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class PlanSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        // Récupérer les IDs existants dans les tables `clients` et `entraineurs`
        $clientIds = DB::table('clients')->pluck('cli_id')->toArray();
        $entraineurIds = DB::table('entraineurs')->pluck('ent_id')->toArray();

        // Ici on verifie que les foreign keys ont bien été créées au paravant
        // Si les tables clients et/ou entraineurs ne contiennent aucun enregistrement, on affiche un message d'erreur
        if (empty($clientIds) || empty($entraineurIds)) {
            $this->command->error('Les tables clients et/ou entraineurs ne contiennent aucun enregistrement.');
            return;
        }

        DB::table('plans')->insert([
            'pla_nom' => Str::random(10), // Utiliser un nom aléatoire valide
            'pla_debut' => now()->format('Y-m-d'), // Utiliser une date valide
            'pla_fin' => now()->addDays(rand(30, 365))->format('Y-m-d'), // Utiliser une date valide
            'pla_prix' => rand(100, 1000), // Utiliser un prix aléatoire valide
            'pla_cli_id' => $clientIds[array_rand($clientIds)], // ID aléatoire mais valide de `clients`
            'pla_ent_id' => $entraineurIds[array_rand($entraineurIds)], // ID aléatoire mais valide de `entraineurs`
            'created_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
            'updated_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
        ]);
    }
}

