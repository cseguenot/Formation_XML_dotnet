<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
   <xsl:output method="xml" encoding="utf-8" indent="yes" />
   <xsl:strip-space elements="*"/>
     
   <xsl:template match="CollectionsBD">
      <Albums>
         <xsl:for-each select="CollectionBD/Albums/Album">
            <xsl:sort select="@Année"/>
            <Album>
               <xsl:attribute name="Année">
                  <xsl:value-of select="@Année"/>
               </xsl:attribute>         
               <xsl:attribute name="Titre">
                  <xsl:value-of select="@Titre"/>
               </xsl:attribute>
               <xsl:attribute name="Collection">
                  <xsl:value-of select="../../@Nom"/>
               </xsl:attribute>
            </Album>   
         </xsl:for-each>
      </Albums>
   </xsl:template>
</xsl:stylesheet>