<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class PaiementSeeder extends Seeder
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

        $status = ['paid', 'pending', 'refused'];
        DB::table('paiements')->insert([
            'pai_date' => now()->format('Y-m-d'), // Utiliser une date valide
            'pai_somme' => rand(50, 500), // Utilise une somme aléatoire entre 50 et 500 pour l'exemple
            'pai_statut' => $status[array_rand($status)], // On prend un statut aléatoire parmi les 3 proposés
            'pai_cli_id' => $clientIds[array_rand($clientIds)], // ID aléatoire mais valide de `clients`
            'pai_ent_id' => $entraineurIds[array_rand($entraineurIds)], // ID aléatoire mais valide de `entraineurs`
            'created_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
            'updated_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
        ]);
    }
}

