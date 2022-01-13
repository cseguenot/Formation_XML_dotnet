<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="xml" encoding="utf-8" indent="yes" />
	<xsl:strip-space elements="*"/>

	<!-- Recopie les éléments CollectionBD en reprenant
        les éléments enfants Albums et les attributs-->
	<xsl:template match="CollectionBD">
		<xsl:copy>
			<xsl:apply-templates select="Albums|@*"/>
		</xsl:copy>
	</xsl:template>

	<!-- Template pour la copie des éléments CollectionsBD et Albums, et des attributs -->
	<xsl:template match="CollectionsBD|Albums|@*">
		<xsl:copy>
			<xsl:apply-templates/>
		</xsl:copy>
	</xsl:template>

	<xsl:template match="Album">
		<!-- Création d'un élément Album -->
		<Album>
			<!-- Pour chaque attribut de l'élément source... -->
			<xsl:for-each select="@*">
				<!-- ...on crée un sous-élément de même nom -->
				<xsl:element name="{name()}">
					<!-- en lui affectant la valeur de l'attribut -->
					<xsl:value-of select="."/>
				</xsl:element>
			</xsl:for-each>
		</Album>
	</xsl:template>
</xsl:stylesheet>