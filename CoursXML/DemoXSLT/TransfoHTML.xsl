<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
   <xsl:output method="html" encoding="utf-8" indent="yes" />
   <xsl:strip-space elements="*"/>
   
   <xsl:template match="CollectionsBD">
      <html>
         <head>
            <title>Collections BD</title>
         </head>
         <body>
            <xsl:for-each select="CollectionBD">
               <h2><xsl:value-of select="@Nom"/></h2>
               <table border="1">
                  <tr>
                     <th>Id</th>
                     <th>Titre</th>
                     <th>Année</th>
                  </tr>
                  <xsl:for-each select="Albums/Album">
                     <tr>
                        <td><xsl:value-of select="@Id"/></td>
                        <td><xsl:value-of select="@Titre"/></td>
                        <td><xsl:value-of select="@Année"/></td>
                     </tr>            
                  </xsl:for-each>
               </table>
            </xsl:for-each>               
         </body>
      </html>
   </xsl:template>
</xsl:stylesheet>