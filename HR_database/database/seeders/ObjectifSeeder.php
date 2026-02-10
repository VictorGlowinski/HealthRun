<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class ObjectifSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        // Récupérer les IDs existants dans la table `clients`
        $clientIds = DB::table('clients')->pluck('cli_id')->toArray();

        // Ici on verifie que les foreign keys ont bien été créées au paravant
        // Si la tables clients ne contient aucun enregistrement, on affiche un message d'erreur
        if (empty($clientIds)) {
            $this->command->error('La table clients ne contient aucun enregistrement.');
            return;
        }

        DB::table('objectifs')->insert([
            'obj_description' => Str::random(10), // Valeur aléatoire de 10 caractères pour la description
            'obj_date_debut' => now()->format('Y-m-d'), // valeur de la date actuelle
            'obj_date_fin' => now()->addDays(rand(1, 100))->format('Y-m-d'), // valeur de la date actuelle + un nombre de jours aléatoire
            'obj_statut' => Str::random(10), // Valeur aléatoire de 10 caractères pour le statut
            'obj_cli_id' => $clientIds[array_rand($clientIds)], // ID aléatoire mais valide de `clients`
            'created_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
            'updated_at' => now()->format('Y-m-d H:i:s'), // Utiliser une date et heure valide
        ]);
    }
}
