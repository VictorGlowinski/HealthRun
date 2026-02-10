<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Run the migrations.
     */
    public function up(): void
    {
        Schema::create('commentaires', function (Blueprint $table) {
            $table->id('com_id');
            $table->string('com_contenu');
            $table->string('com_date');
            $table->unsignedBigInteger('com_cli_id');
            $table->foreign('com_cli_id')->references('cli_id')->on('clients');
            $table->unsignedBigInteger('com_exe_id');
            $table->foreign('com_exe_id')->references('exe_id')->on('exercices');
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('commentaires');
    }
};
