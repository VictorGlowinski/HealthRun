<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class CommentaireSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        // Récupérer les IDs existants dans les tables `clients` et `exercices`
        $clientIds = DB::table('clients')->pluck('cli_id')->toArray();
        $exerciceIds = DB::table('exercices')->pluck('exe_id')->toArray();

        // Ici on verifie que les foreign keys ont bien été créées au paravant
        // Si les tables clients et/ou exercices ne contiennent aucun enregistrement, on affiche un message d'erreur
        if (empty($clientIds) || empty($exerciceIds)) {
            $this->command->error('Les tables clients et/ou exercices ne contiennent aucun enregistrement.');
            return;
        }

        DB::table('commentaires')->insert([
            'com_contenu' => Str::random(50), // Valeur aléatoire de 50 caractères pour le contenu du commentaire
            'com_date' => now()->format('Y-m-d'), // valeur de la date actuelle
            'com_cli_id' => $clientIds[array_rand($clientIds)], // ID aléatoire mais valide de `clients`
            'com_exe_id' => $exerciceIds[array_rand($exerciceIds)], // ID aléatoire mais valide de `exercices`
            'created_at' => now()->format('Y-m-d H:i:s'), // date et heure actuelles
            'updated_at' => now()->format('Y-m-d H:i:s'), // date et heure actuelles
        ]);
    }
}

